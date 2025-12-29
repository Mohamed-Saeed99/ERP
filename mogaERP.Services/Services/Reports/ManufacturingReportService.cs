using Microsoft.Extensions.Logging;
using mogaERP.Domain.Contracts.ManufacturingModule;
using mogaERP.Domain.Interfaces.Common;
using mogaERP.Domain.Interfaces.Reports;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Services.Services.Reports;

public class ManufacturingReportService(IUnitOfWork unitOfWork, ILogger<ManufacturingReportService> logger)
    : IManufacturingReportService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly ILogger<ManufacturingReportService> _logger = logger;

    public async Task<ApiResponse<List<ManufacturingOrderReportResult>>> GetManufacturingOrdersReportAsync( GetManufacturingOrdersReportRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var fromDate = request.FromDate?.Date ?? DateTime.MinValue;
            var toDate = request.ToDate?.Date.AddDays(1).AddTicks(-1) ?? DateTime.MaxValue;

            var orders = await _unitOfWork.Repository<ManufacturingOrder>()
                .Query(x => x.PlannedStartDate >= fromDate && x.PlannedEndDate <= toDate)
                .Include(x => x.Product)
                .Include(x => x.Operations)
                .Include(x => x.ManufacturingOrderItems)
                .ToListAsync(cancellationToken);

            var now = DateTime.Now;

            var result = new List<ManufacturingOrderReportResult>();

            foreach (var mo in orders)
            {
                var opReports = mo.Operations
                    .OrderBy(o => o.Sequence)
                    .Select(op =>
                    {
                        double actualHours = 0;
                        if (op.EndedAt.HasValue && op.StartedAt.HasValue)
                        {
                            actualHours = (op.EndedAt.Value - op.StartedAt.Value).TotalHours;
                        }
                        double expectedHours = op.ExpectedHours ?? 0;

                        double efficiency = 0;
                        if (actualHours > 0)
                            efficiency = (expectedHours / actualHours) * 100;

                        int completion = 0;
                        var statusStr = op.Status.ToString();
                        if (statusStr.Equals("Done", StringComparison.OrdinalIgnoreCase) ||
                            statusStr.Equals("Completed", StringComparison.OrdinalIgnoreCase))
                            completion = 100;
                        else if (statusStr.Equals("InProgress", StringComparison.OrdinalIgnoreCase) ||
                                 statusStr.Equals("Running", StringComparison.OrdinalIgnoreCase))
                            completion = 50;
                        else
                            completion = 0;

                        return new ManufacturingOrderOperationReport
                        {
                            OperationName = op.OperationName,
                            Sequence = op.Sequence,
                            ExpectedHours = Math.Round(expectedHours, 6),
                            ActualHours = Math.Round(actualHours, 6),
                            StartedAt = op.StartedAt,
                            EndedAt = op.EndedAt,
                            Status = statusStr,
                            CompletionPercentage = completion,
                            EfficiencyPercentage = Math.Round(efficiency, 6),
                        };
                    })
                    .ToList();

                double totalExpectedHours = opReports.Sum(o => o.ExpectedHours);
                double totalActualHours = opReports.Sum(o => o.ActualHours);

                var totalOperations = opReports.Count;
                var completedOperations = opReports.Count(o =>
                    o.CompletionPercentage >= 100);
                int progressPercentage = totalOperations == 0 ? 0 : (int)Math.Round((double)completedOperations / totalOperations * 100);

                double totalEfficiencyPercentage;
                if (totalActualHours <= 0)
                {
                    totalEfficiencyPercentage = totalExpectedHours == 0 ? 0 : double.PositiveInfinity;
                }
                else
                {
                    totalEfficiencyPercentage = (totalExpectedHours / totalActualHours) * 100;
                }

                bool isFinished = mo.ActualEndDate.HasValue;
                bool isDelayed = false;
                if (mo.PlannedEndDate.HasValue)
                {
                    if (isFinished)
                        isDelayed = mo.ActualEndDate.Value > mo.PlannedEndDate.Value;
                    else
                        isDelayed = now > mo.PlannedEndDate.Value;
                }

                var report = new ManufacturingOrderReportResult
                {
                    OrderNumber = mo.OrderNumber,
                    ProductName = mo.Product?.ProductName ?? string.Empty,
                    QuantityPlanned = mo.RequiredQuantity,
                    QuantityProduced = mo.ProducedQuantity ?? 0,

                    PlannedStartDate = mo.PlannedStartDate,
                    PlannedEndDate = mo.PlannedEndDate,
                    ActualStartDate = mo.ActualStartDate,
                    ActualEndDate = mo.ActualEndDate,

                    CurrentOperationName = mo.CurrentOperationName ?? string.Empty,

                    ProgressPercentage = progressPercentage,
                    TotalExpectedHours = Math.Round(totalExpectedHours, 6),
                    TotalActualHours = Math.Round(totalActualHours, 6),
                    TotalEfficiencyPercentage = double.IsPositiveInfinity(totalEfficiencyPercentage)
                        ? double.MaxValue
                        : Math.Round(totalEfficiencyPercentage, 6),
                    IsDelayed = isDelayed,
                    Operations = opReports
                };

                result.Add(report);
            }

            return ApiResponse<List<ManufacturingOrderReportResult>>.Success(AppErrors.Success, result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate manufacturing orders report from {FromDate} to {ToDate}", request.FromDate, request.ToDate);
            return ApiResponse<List<ManufacturingOrderReportResult>>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<List<MaterialConsumptionReportResult>>> GetMaterialConsumptionReportAsync(
            GetMaterialConsumptionReportRequest request,
            CancellationToken cancellationToken = default)
    {
        try
        {
            var fromDate = request.FromDate?.Date ?? DateTime.MinValue;
            var toDate = request.ToDate?.Date.AddDays(1).AddTicks(-1) ?? DateTime.MaxValue;

            var store = await _unitOfWork.Repository<Store>()
                .GetByIdAsync(request.StoreId, cancellationToken);

            if (store == null)
                return ApiResponse<List<MaterialConsumptionReportResult>>.Failure(AppErrors.NotFound);

            var orders = await _unitOfWork.Repository<ManufacturingOrder>()
                .Query(x => x.PlannedStartDate >= fromDate && x.PlannedEndDate <= toDate)
                .Include(x => x.Product)
                .Include(x => x.ManufacturingOrderItems)
                    .ThenInclude(i => i.Item)
                .Include(x => x.ManufacturingOrderItems)
                    .ThenInclude(i => i.Unit)
                .ToListAsync(cancellationToken);

            var report = orders.Select(mo =>
            {
                var groupedMaterials = mo.ManufacturingOrderItems
                    .GroupBy(i => new { i.Item.Name })
                    .Select(g => {
                        var totalRequired = g.Sum(x => x.QuantityRequired);
                        var totalEffective = g.Sum(x => x.QuantityEffective);
                        var lossPercentage = totalRequired == 0 ? 0 : ((totalRequired - totalEffective) / totalRequired) * 100;
                        var consumptionEfficiency = totalRequired == 0 ? 0 : (totalEffective / totalRequired) * 100;

                        var unitCost = g.First().Item.PriceAfterTax;
                        var totalCost = totalEffective * unitCost;

                        return new MaterialConsumptionItem
                        {
                            ItemName = g.Key.Name,
                            UnitName = g.Key.Name,
                            QuantityRequired = totalRequired,
                            QuantityEffective = totalEffective,
                            LossPercentage = Math.Round(lossPercentage, 2),
                            ConsumptionEfficiency = Math.Round(consumptionEfficiency, 2),
                            UnitCost = unitCost,
                            TotalCost = totalCost
                        };
                    }).ToList();

                var totalMaterialsCost = groupedMaterials.Sum(m => m.TotalCost);

                return new MaterialConsumptionReportResult
                {
                    OrderNumber = mo.OrderNumber,
                    ProductName = mo.Product.ProductName,
                    StoreName = store.Name,
                    TotalMaterialsCost = totalMaterialsCost,
                    Materials = groupedMaterials
                };
            }).ToList();

            return ApiResponse<List<MaterialConsumptionReportResult>>.Success(AppErrors.Success, report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate final material consumption report for StoreId: {StoreId}, FromDate: {FromDate}, ToDate: {ToDate}", request.StoreId, request.FromDate, request.ToDate);
            return ApiResponse<List<MaterialConsumptionReportResult>>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<List<OperationsReportResult>>> GetOperationsReportAsync(
        GetOperationsReportRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var fromDate = request.FromDate?.Date ?? DateTime.MinValue;
            var toDate = request.ToDate?.Date.AddDays(1).AddTicks(-1) ?? DateTime.MaxValue;

            var orders = await _unitOfWork.Repository<ManufacturingOrder>()
                .Query(x => x.PlannedStartDate >= fromDate && x.PlannedEndDate <= toDate)
                .Include(x => x.Product)
                .Include(x => x.Operations)
                .Include(x => x.ManufacturingOrderItems)
                .ToListAsync(cancellationToken);

            var report = new List<OperationsReportResult>();

            foreach (var mo in orders)
            {
                decimal quantityPlanned = mo.RequiredQuantity;
                decimal quantityProduced = mo.ProducedQuantity ?? mo.ManufacturingOrderItems.Sum(i => (decimal?)i.QuantityEffective ?? 0m);

                var ops = mo.Operations
                    .OrderBy(o => o.Sequence)
                    .Select(o =>
                    {
                        double? actualHours = null;
                        if (o.StartedAt.HasValue && o.EndedAt.HasValue)
                        {
                            var diff = (o.EndedAt.Value - o.StartedAt.Value).TotalHours;
                            if (diff > 0) actualHours = diff;
                        }

                        double? expectedHours = o.ExpectedHours;

                        decimal completion = o.Status switch
                        {
                            ManufacturingOperationStatus.Completed => 100m,
                            ManufacturingOperationStatus.InProgress => 50m,
                            _ => 0m
                        };

                        decimal? efficiency = null;
                        if (expectedHours.HasValue && actualHours.HasValue && actualHours.Value > 0)
                        {
                            efficiency = Math.Round((decimal)expectedHours.Value / (decimal)actualHours.Value * 100m, 3);
                        }

                        decimal? actualHoursPerUnit = null;
                        decimal? expectedHoursPerUnit = null;
                        if (quantityProduced > 0)
                        {
                            if (actualHours.HasValue) actualHoursPerUnit = Math.Round((decimal)actualHours.Value / quantityProduced, 6);
                            if (expectedHours.HasValue) expectedHoursPerUnit = Math.Round((decimal)expectedHours.Value / quantityProduced, 6);
                        }

                        bool isZeroActual = actualHours.HasValue && actualHours.Value <= 0.000001;
                        bool isSuspiciouslyHighEfficiency = efficiency.HasValue && efficiency.Value > 1000m;
                        bool isMissingTimes = !(o.StartedAt.HasValue && o.EndedAt.HasValue);

                        return new OperationDetail
                        {
                            OperationName = o.OperationName,
                            Sequence = o.Sequence,
                            ExpectedHours = expectedHours,
                            ActualHours = actualHours,
                            ExpectedHoursPerUnit = expectedHoursPerUnit,
                            ActualHoursPerUnit = actualHoursPerUnit,
                            StartedAt = o.StartedAt,
                            EndedAt = o.EndedAt,
                            Status = o.Status.ToString(),
                            CompletionPercentage = completion,
                            EfficiencyPercentage = efficiency ?? 0m,
                            Flags = new OperationFlags
                            {
                                IsMissingTimes = isMissingTimes,
                                IsZeroActualHours = isZeroActual,
                                IsHighEfficiency = isSuspiciouslyHighEfficiency
                            }
                        };
                    })
                    .ToList();

                double totalExpectedHoursDouble = mo.Operations.Where(o => o.ExpectedHours.HasValue).Sum(o => o.ExpectedHours!.Value);
                double totalActualHoursDouble = mo.Operations
                    .Select(o =>
                        (o.StartedAt.HasValue && o.EndedAt.HasValue)
                            ? (o.EndedAt.Value - o.StartedAt.Value).TotalHours
                            : 0d)
                    .Sum();

                decimal totalExpectedHours = Math.Round((decimal)totalExpectedHoursDouble, 6);
                decimal totalActualHours = Math.Round((decimal)totalActualHoursDouble, 6);

                decimal overallEfficiencyPercentage = 0m;
                if (totalActualHours > 0)
                    overallEfficiencyPercentage = Math.Round(totalExpectedHours / totalActualHours * 100m, 3);

                int opsCount = mo.Operations.Count;
                int opsCompleted = mo.Operations.Count(o => o.Status == ManufacturingOperationStatus.Completed);
                decimal progressPercentage = opsCount == 0 ? 0m : Math.Round((decimal)opsCompleted / opsCount * 100m, 2);

                bool isDelayed = false;
                if (mo.PlannedEndDate != default && mo.ActualEndDate.HasValue)
                {
                    isDelayed = mo.ActualEndDate.Value > mo.PlannedEndDate;
                }

                var actualDurations = mo.Operations
                    .Where(o => o.StartedAt.HasValue && o.EndedAt.HasValue)
                    .Select(o => (o.EndedAt.Value - o.StartedAt.Value).TotalHours)
                    .Where(d => d > 0)
                    .ToList();

                double avgActualHours = actualDurations.Any() ? actualDurations.Average() : 0d;
                double stdDevActualHours = 0d;
                if (actualDurations.Count > 1)
                {
                    var avg = avgActualHours;
                    stdDevActualHours = Math.Sqrt(actualDurations.Select(d => Math.Pow(d - avg, 2)).Sum() / (actualDurations.Count - 1));
                }

                var orderResult = new OperationsReportResult
                {
                    OrderNumber = mo.OrderNumber,
                    ProductName = mo.Product?.ProductName ?? string.Empty,
                    QuantityPlanned = quantityPlanned,
                    QuantityProduced = quantityProduced,
                    PlannedStartDate = mo.PlannedStartDate,
                    PlannedEndDate = mo.PlannedEndDate,
                    ActualStartDate = mo.ActualStartDate,
                    ActualEndDate = mo.ActualEndDate,
                    CurrentOperationName = mo.CurrentOperationName,
                    Operations = ops,
                    Summary = new OperationsSummary
                    {
                        TotalExpectedHours = totalExpectedHours,
                        TotalActualHours = totalActualHours,
                        OverallEfficiencyPercentage = overallEfficiencyPercentage,
                        ProgressPercentage = progressPercentage,
                        IsDelayed = isDelayed,
                        AverageOperationHours = Math.Round((decimal)avgActualHours, 6),
                        StdDevOperationHours = Math.Round((decimal)stdDevActualHours, 6),
                        OpsCount = opsCount,
                        OpsCompleted = opsCompleted
                    }
                };

                report.Add(orderResult);
            }

            return ApiResponse<List<OperationsReportResult>>.Success(AppErrors.Success, report);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate operations report: {Message}", ex.Message);
            return ApiResponse<List<OperationsReportResult>>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<List<ManufacturingOrderCostReportResult>>> GetManufacturingOrdersCostReportAsync(
    GetManufacturingOrderCostReportRequest request,
    CancellationToken cancellationToken = default)
    {
        try
        {
            var fromDate = request.FromDate?.Date ?? DateTime.MinValue;
            var toDate = request.ToDate?.Date.AddDays(1).AddTicks(-1) ?? DateTime.MaxValue;

            var orders = await _unitOfWork.Repository<ManufacturingOrder>()
                .Query(x => x.PlannedStartDate >= fromDate && x.PlannedEndDate <= toDate)
                .Include(x => x.Product)
                .Include(x => x.ManufacturingOrderItems)
                    .ThenInclude(moi => moi.Item)
                .Include(x => x.Operations)
                .ToListAsync(cancellationToken);

            var result = new List<ManufacturingOrderCostReportResult>();

            foreach (var mo in orders)
            {
                var itemsReport = mo.ManufacturingOrderItems.Select(i =>
                {
                    var effectiveQty = i.QuantityEffective;
                    var totalCost = effectiveQty * i.Item.Cost;

                    return new ManufacturingOrderItemCostReport
                    {
                        ItemName = i.Item.Name,
                        QuantityRequired = i.QuantityRequired,
                        EffectiveQuantity = effectiveQty,
                        UnitCost = i.Item.Cost,
                        TotalCost = Math.Round(totalCost, 2)
                    };
                }).ToList();

                var totalMaterialCost = itemsReport.Sum(i => i.TotalCost);

                var operationsReport = mo.Operations.Select(op =>
                {
                    double actualHours = 0;
                    if (op.StartedAt.HasValue && op.EndedAt.HasValue)
                        actualHours = (op.EndedAt.Value - op.StartedAt.Value).TotalHours;

                    return new ManufacturingOrderOperationCostReport
                    {
                        OperationName = op.OperationName,
                        ExpectedHours = op.ExpectedHours ?? 0,
                        ActualHours = Math.Round(actualHours, 2),
                        LaborCost = Math.Round((decimal)actualHours * mo.LaborCost, 2),
                        Status = op.Status.ToString()
                    };
                }).ToList();

                var totalLaborCost = mo.LaborCost;

                var report = new ManufacturingOrderCostReportResult
                {
                    OrderNumber = mo.OrderNumber,
                    ProductName = mo.Product?.ProductName ?? string.Empty,
                    QuantityPlanned = mo.RequiredQuantity,
                    QuantityProduced = mo.ProducedQuantity ?? 0,
                    TotalMaterialCost = totalMaterialCost,
                    TotalLaborCost = totalLaborCost,
                    TotalOperatingExpenses = mo.OperatingExpenses,
                    Items = itemsReport,
                    Operations = operationsReport
                };

                result.Add(report);
            }

            return ApiResponse<List<ManufacturingOrderCostReportResult>>.Success(AppErrors.Success, result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate manufacturing orders cost report from {FromDate} to {ToDate}", request.FromDate, request.ToDate);
            return ApiResponse<List<ManufacturingOrderCostReportResult>>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<List<ManufacturingOrderMaterialReportResult>>> GetMaterialUsageReportAsync(GetManufacturingOrderMaterialReportRequest request ,
    CancellationToken cancellationToken = default)
    {
        try
        {
            var start = request.FromDate?.Date ?? DateTime.MinValue;
            var end = request.ToDate?.Date.AddDays(1).AddTicks(-1) ?? DateTime.MaxValue;

            var orders = await _unitOfWork.Repository<ManufacturingOrder>()
                .Query(x => x.PlannedStartDate >= start && x.PlannedEndDate <= end)
                .Include(x => x.Product)
                .Include(x => x.ManufacturingOrderItems)
                    .ThenInclude(x => x.Item)
                .Include(x => x.ManufacturingOrderItems)
                    .ThenInclude(x => x.Unit)
                .ToListAsync(cancellationToken);

            var result = new List<ManufacturingOrderMaterialReportResult>();

            foreach (var mo in orders)
            {
                var materialItems = mo.ManufacturingOrderItems.Select(item =>
                {
                    decimal effectiveQty = item.QuantityEffective;
                    decimal unitCost = item.Item?.Cost ?? 0;
                    decimal totalCost = effectiveQty * unitCost;

                    return new MaterialReportItem
                    {
                        ItemName = item.Item?.Name ?? string.Empty,
                        QuantityRequired = item.QuantityRequired,
                        EffectiveQuantity = effectiveQty,
                        UnitCost = unitCost,
                        TotalCost = totalCost,
                        LossPercentage = item.LossPercentage ?? 0,
                        Notes = item.Notes ?? string.Empty
                    };
                }).ToList();

                var totalMaterialCost = materialItems.Sum(x => x.TotalCost);

                var report = new ManufacturingOrderMaterialReportResult
                {
                    OrderNumber = mo.OrderNumber,
                    ProductName = mo.Product?.ProductName ?? string.Empty,
                    QuantityPlanned = mo.RequiredQuantity,
                    QuantityProduced = mo.ProducedQuantity ?? 0,
                    TotalMaterialCost = totalMaterialCost,
                    Items = materialItems
                };

                result.Add(report);
            }

            return ApiResponse<List<ManufacturingOrderMaterialReportResult>>.Success(AppErrors.Success , result);
        }
        catch (Exception ex)
        {
            return ApiResponse<List<ManufacturingOrderMaterialReportResult>>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<List<MaterialLossReportResult>>> GetMaterialLossReportAsync(
    GetMaterialLossReportRequest request ,
    CancellationToken cancellationToken = default)
    {
        try
        {
            var from = request.FromDate?.Date ?? DateTime.MinValue;
            var to = request.ToDate?.Date.AddDays(1).AddTicks(-1) ?? DateTime.MaxValue;

            var orders = await _unitOfWork.Repository<ManufacturingOrder>()
                .Query(x => x.PlannedStartDate >= from && x.PlannedEndDate <= to)
                .Include(mo => mo.Product)
                .Include(x => x.ManufacturingOrderItems)
                    .ThenInclude(i => i.Item)
                .Include(x => x.ManufacturingOrderItems)
                    .ThenInclude(i => i.Unit)

                .ToListAsync(cancellationToken);

            var result = new List<MaterialLossReportResult>();

            foreach (var mo in orders)
            {
                var itemsReport = new List<MaterialLossItem>();
                decimal totalLossCost = 0;

                foreach (var item in mo.ManufacturingOrderItems)
                {
                    var effectiveQty = item.QuantityEffective;
                    var producedQty = mo.ProducedQuantity ?? mo.RequiredQuantity;
                    var lostQty = effectiveQty - producedQty;
                    var lossCost = lostQty * item.Item.AverageCost;
                    totalLossCost += lossCost;

                    itemsReport.Add(new MaterialLossItem
                    {
                        ItemName = item.Item.Name,
                        QuantityRequired = item.QuantityRequired,
                        EffectiveQuantity = effectiveQty,
                        UnitCost = item.Item.AverageCost,
                        LostQuantity = lostQty,
                        LossPercentage = effectiveQty == 0 ? 0 : (lostQty / effectiveQty) * 100,
                        LossCost = lossCost
                    });
                }

                result.Add(new MaterialLossReportResult
                {
                    OrderNumber = mo.OrderNumber,
                    ProductName = mo.Product.ProductName,
                    QuantityPlanned = mo.RequiredQuantity,
                    QuantityProduced = mo.ProducedQuantity ?? mo.RequiredQuantity,
                    TotalLossCost = totalLossCost,
                    Items = itemsReport
                });
            }

            return ApiResponse<List<MaterialLossReportResult>>.Success(AppErrors.Success, result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate material loss report");
            return ApiResponse<List<MaterialLossReportResult>>.Failure(AppErrors.TransactionFailed);
        }
    }
}