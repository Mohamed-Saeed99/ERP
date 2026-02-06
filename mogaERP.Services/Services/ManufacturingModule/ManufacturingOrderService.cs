using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using mogaERP.Domain.Contracts.InventoryModule.MaterialIssues;
using mogaERP.Domain.Contracts.ManufacturingModule;
using mogaERP.Domain.Entities;
using mogaERP.Domain.Enums;
using mogaERP.Domain.Interfaces.AccountingModule;
using mogaERP.Domain.Interfaces.Common;
using mogaERP.Domain.Interfaces.InventoryModule;
using mogaERP.Domain.Interfaces.ManufacturingModule;
using mogaERP.Domain.Interfaces.SettingsModule;
using mogaERP.Domain.Wrappers;
using mogaERP.Services.Services.AccountingModule;
using mogaERP.Services.Services.SettingsModule;
using mogaERP.Services.Specifications.ManufacturingModule;
using System.Threading;
using static mogaERP.Services.Specifications.ItemSpecification;
using static mogaERP.Services.Specifications.ManufacturingOrderSpecification;

namespace mogaERP.Services.Services.ManufacturingModule;

public class ManufacturingOrderService : IManufacturingOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IReceiptPermissionService _receiptPermissionService;
    private readonly IDailyRestrictionService _dailyRestrictionService;
    private readonly IMaterialIssuePermissionService _materialIssuePermissionService;
    private readonly ILogger<ManufacturingOrderService> _logger;
    private readonly ISettingsService _settingsService;

    public ManufacturingOrderService(
        IUnitOfWork unitOfWork,
        IDailyRestrictionService dailyRestrictionService,
        IReceiptPermissionService receiptPermissionService,
        IMaterialIssuePermissionService materialIssuePermissionService,
        ILogger<ManufacturingOrderService> logger,
        ISettingsService settingsService
        )
    {
        _unitOfWork = unitOfWork;
        _dailyRestrictionService = dailyRestrictionService;
        _materialIssuePermissionService = materialIssuePermissionService;
        _logger = logger;
        _settingsService = settingsService;
    }

    public async Task<ApiResponse<ItemStoreBalanceResponse>> GetItemStoreBalanceAsync(int itemId, int storeId, CancellationToken cancellationToken = default)
    {
        try
        {
            var batches = await _unitOfWork.Repository<ItemBatch>()
                .Query(b => b.ItemId == itemId
                         && b.StoreId == storeId
                         && b.RemainingQuantity > 0
                         && (b.IsDeleted == false || b.IsDeleted == null)
                         && (!b.ExpiryDate.HasValue || b.ExpiryDate.Value >= DateTime.Now))
                .ToListAsync(cancellationToken);

            _logger.LogInformation("Direct query batches for ItemId {ItemId} in StoreId {StoreId}: {BatchCount}",
                itemId, storeId, batches.Count);

            var totalAvailable = batches.Sum(b => b.RemainingQuantity);

            var response = new ItemStoreBalanceResponse
            {
                ItemId = itemId,
                StoreId = storeId,
                AvailableQuantity = totalAvailable
            };

            return ApiResponse<ItemStoreBalanceResponse>.Success(AppErrors.Success, response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting item balance for ItemId {ItemId} in StoreId {StoreId}", itemId, storeId);
            return ApiResponse<ItemStoreBalanceResponse>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<ManufacturingOrderResponse>> CreateAsync(
           ManufacturingOrderRequest request,
           CancellationToken cancellationToken = default)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var product = await _unitOfWork.Repository<Product>()
                .GetByIdAsync(request.ProductId, cancellationToken);

            if (product == null)
                return ApiResponse<ManufacturingOrderResponse>.Failure(
                    new ErrorModel("المنتج غير موجود", AppStatusCode.NotFound));

            var order = new ManufacturingOrder
            {
                OrderNumber = await GenerateManufacturingNumber(cancellationToken),
                ProductId = request.ProductId,
                RequiredQuantity = request.RequiredQuantity,
                ProducedQuantity = 0,
                PlannedStartDate = request.PlannedStartDate,
                PlannedEndDate = request.PlannedEndDate,
                IsUrgent = request.IsUrgent,
                OrderStatus = ManufacturingOrderStatus.InProgress,
                ManufacturingOrderItems = request.ManufacturingOrderItems.Select(i => new ManufacturingOrderItem
                {
                    ItemId = i.ItemId,
                    UnitId = i.UnitId,
                    QuantityRequired = i.QuantityRequired,
                    LossPercentage = i.LossPercentage,
                    Notes = i.Notes ?? string.Empty
                }).ToList()
            };

            await _unitOfWork.Repository<ManufacturingOrder>().AddAsync(order, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            foreach (var i in order.ManufacturingOrderItems)
            {
                i.Item = await _unitOfWork.Repository<Item>().GetByIdAsync(i.ItemId, cancellationToken);
                i.Unit = await _unitOfWork.Repository<ItemUnit>().GetByIdAsync(i.UnitId, cancellationToken);
            }

            decimal totalOrderValue = order.ManufacturingOrderItems
                .Sum(x => x.QuantityEffective * x.Item.AverageCost);

            decimal totalOperatingExpenses = (request.TotalOperatingExpenses / 100m) * totalOrderValue;
            decimal totalLaborCost = (request.TotalLaborCost / 100m) * totalOrderValue;

            order.OperatingExpenses = totalOperatingExpenses;
            order.LaborCost = totalLaborCost;
            _unitOfWork.Repository<ManufacturingOrder>().Update(order);

            var productionStore = await _unitOfWork.Repository<Store>()
                .GetByIdAsync(request.ProductionStoreId, cancellationToken);

            if (productionStore == null)
                return ApiResponse<ManufacturingOrderResponse>.Failure(
                    new ErrorModel("المخزن غير موجود", AppStatusCode.NotFound));

            var settingsResult = await _settingsService.GetAsync(cancellationToken);

            var OperatingExpensesAccountId = settingsResult.Result.OperatingExpensesAccountId;
            var WageExpensesAccountId = settingsResult.Result.WageExpensesAccountId;

            var dailyRestriction = new DailyRestriction
            {
                RestrictionNumber = await _dailyRestrictionService.GenerateRestrictionNumberAsync(cancellationToken),
                DocumentNumber = order.OrderNumber,
                RestrictionType = RestrictionTypes.CompoundEntry,
                AccountingGuidance = AccountingGuidances.Manufacturing,
                RestrictionDate = DateTime.Now,
                Description = $"أمر تصنيع رقم {order.OrderNumber}",
                Details = new List<DailyRestrictionDetail>
                {
                    new DailyRestrictionDetail
                    {
                        AccountId = productionStore.AccountId,
                        Debit = totalOperatingExpenses + totalLaborCost ,
                        Credit = 0,
                        Note = "من حساب مراقبة الإنتاج تحت التشغيل",
                        From = productionStore.Name,
                        To = "المصروفات التشغيلية"
                    },
                    new DailyRestrictionDetail
                    {
                        AccountId = OperatingExpensesAccountId,
                        Debit = 0,
                        Credit = totalOperatingExpenses,
                        Note = "مصروفات تشغيلية متنوعة",
                        From = "المصروفات التشغيلية",
                        To = productionStore.Name
                    },
                    new DailyRestrictionDetail
                    {
                        AccountId = WageExpensesAccountId,
                        Debit = 0,
                        Credit = totalLaborCost,
                        Note = "أجور عمال",
                        From = "أجور العمال",
                        To = productionStore.Name
                    }
                }
            };

            await _unitOfWork.Repository<DailyRestriction>().AddAsync(dailyRestriction, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            order.DailyRestrictionId = dailyRestriction.Id;
            _unitOfWork.Repository<ManufacturingOrder>().Update(order);
            await _unitOfWork.CompleteAsync(cancellationToken);

            var permissionRequest = new MaterialIssuePermissionRequest
            {
                PermissionDate = DateTime.Now,
                StoreId = request.ProductionStoreId,
                Type = MaterialIssueType.Manufacturing.ToString(),
                TargetId = order.Id,
                IsAutoIssue = true,
                Notes = $"إذن صرف مواد لأمر تصنيع رقم {order.OrderNumber}",
                Items = order.ManufacturingOrderItems.Select(i => new MaterialIssueItemRequest
                {
                    ItemId = i.ItemId,
                    Quantity = i.QuantityEffective,
                    Unit = i.Unit.Name,
                    UnitPrice = i.Item.AverageCost,
                    TotalPrice = i.QuantityEffective * i.Item.AverageCost
                }).ToList()
            };

            _logger.LogInformation("Creating material issue permission for manufacturing order {OrderId}", order.Id);
            _logger.LogInformation("Permission request: StoreId = {StoreId}, Items count = {ItemsCount}",
                permissionRequest.StoreId, permissionRequest.Items.Count);

            foreach (var item in permissionRequest.Items)
            {
                _logger.LogInformation("Item: {ItemId}, Quantity: {Quantity}, UnitPrice: {UnitPrice}",
                    item.ItemId, item.Quantity, item.UnitPrice);
            }

                var materialIssueResult = await _materialIssuePermissionService.CreateForManufacturingAsync(
                permissionRequest,
                order.Id,
                cancellationToken
            );
            _logger.LogInformation("CreateForManufacturingAsync result: IsSuccess = {IsSuccess}, Message = {Message}",
            materialIssueResult.IsSuccess, materialIssueResult.Message);


            if (!materialIssueResult.IsSuccess)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<ManufacturingOrderResponse>.Failure(
                    new ErrorModel(materialIssueResult.Message, AppStatusCode.Failed));
            }

            var productOperations = await _unitOfWork.Repository<ProductionOperationTemplate>()
                .ListAsync(new OperationByProductSpecification(product.Id), cancellationToken);

            var orderOperations = productOperations.OrderBy(o => o.Sequence).Select((op, index) => new ManufacturingOrderOperation
            {
                ManufacturingOrderId = order.Id,
                OperationId = op.Id,
                OperationName = op.OperationName,
                Sequence = op.Sequence,
                ExpectedHours = op.ExpectedHours,
                Status = index == 0 ? ManufacturingOperationStatus.InProgress : ManufacturingOperationStatus.Pending,
                StartedAt = index == 0 ? DateTime.Now : (DateTime?)null
            }).ToList();


            await _unitOfWork.Repository<ManufacturingOrderOperation>().AddRangeAsync(orderOperations, cancellationToken);

            await _unitOfWork.CompleteAsync(cancellationToken);

            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            var response = new ManufacturingOrderResponse
            {
                Id = order.Id,
                ProductId = product.Id,
                ProductName = product.ProductName,
                RequiredQuantity = order.RequiredQuantity,
                ProducedQuantity = order.ProducedQuantity,
                IsUrgent = order.IsUrgent,
                OrderStatus = order.OrderStatus,
                PlannedStartDate = order.PlannedStartDate,
                PlannedEndDate = order.PlannedEndDate,
                DailyRestrictionId = dailyRestriction.Id,
                DailyRestrictionName = dailyRestriction.RestrictionNumber,
                Operations = orderOperations.Select(o => new ManufacturingOrderOperationResponse
                {
                    Id = o.Id,
                    OperationName = o.OperationName,
                    Sequence = o.Sequence,
                    ExpectedHours = o.ExpectedHours,
                    Status = o.Status,
                    StartedAt = o.StartedAt,
                    EndedAt = o.EndedAt
                }).ToList()
            };

            return ApiResponse<ManufacturingOrderResponse>.Success(AppErrors.Success, response);
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Error creating Manufacturing Order");

            return ApiResponse<ManufacturingOrderResponse>.Failure(
                new ErrorModel("حدث خطأ أثناء إنشاء أمر التصنيع", AppStatusCode.Failed));
        }
    }

    public async Task<ApiResponse<PagedResponse<ManufacturingOrderResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default)
    {
        var spec = new ManufacturingOrderSpecification(request);

        var orders = await _unitOfWork.Repository<ManufacturingOrder>()
            .ListAsync(spec, cancellationToken);

        var totalSpec = new ManufacturingOrderSpecification(request);
        totalSpec.DisablePagination();
        var totalCount = await _unitOfWork.Repository<ManufacturingOrder>()
            .CountBySpecAsync(totalSpec, cancellationToken);

        var data = new List<ManufacturingOrderResponse>();

        foreach (var order in orders)
        {
            data.Add(new ManufacturingOrderResponse
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                ProductId = order.ProductId,
                ProductName = order.Product.ProductName,
                RequiredQuantity = order.RequiredQuantity,
                ProducedQuantity = order.ProducedQuantity,
                PlannedStartDate = order.PlannedStartDate,
                PlannedEndDate = order.PlannedEndDate,
                ActualStartDate = order.ActualStartDate,
                ActualEndDate = order.ActualEndDate,
                IsUrgent = order.IsUrgent,
                OrderStatus = order.OrderStatus,
                DailyRestrictionId = order.DailyRestrictionId ?? 0,
                DailyRestrictionName = order.DailyRestriction?.RestrictionNumber ?? "",
                ManufacturingOrderItems = order.ManufacturingOrderItems.Select(i => new ManufacturingOrderItemResponse
                {
                    Id = i.Id,
                    ItemId = i.ItemId,
                    ItemName = i.Item.Name,
                    UnitId = i.UnitId,
                    UnitName = i.Unit.Name,
                    QuantityRequired = i.QuantityRequired,
                    QuantityEffective = i.QuantityEffective,
                    LossPercentage = i.LossPercentage,
                    Notes = i.Notes
                }).ToList()
            });
        }

        var pagedResponse = new PagedResponse<ManufacturingOrderResponse>(data, totalCount, request.PageNumber, request.PageSize);

        return ApiResponse<PagedResponse<ManufacturingOrderResponse>>.Success(AppErrors.Success, pagedResponse);
    }

    public async Task<ApiResponse<ManufacturingOrderResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var order = await _unitOfWork.Repository<ManufacturingOrder>()
            .Query()
            .Include(o => o.ManufacturingOrderItems)
                .ThenInclude(i => i.Item)
            .Include(o => o.ManufacturingOrderItems)
                .ThenInclude(i => i.Unit)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

        if (order == null)
            return ApiResponse<ManufacturingOrderResponse>.Failure(AppErrors.NotFound);

        var response = new ManufacturingOrderResponse
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            ProductId = order.ProductId,
            ProductName = order.Product?.ProductName ?? "",
            RequiredQuantity = order.RequiredQuantity,
            ProducedQuantity = order.ProducedQuantity,
            IsUrgent = order.IsUrgent,
            OrderStatus = order.OrderStatus,
            PlannedStartDate = order.PlannedStartDate,
            PlannedEndDate = order.PlannedEndDate,
            ManufacturingOrderItems = order.ManufacturingOrderItems.Select(i => new ManufacturingOrderItemResponse
            {
                Id = i.Id,
                ItemId = i.ItemId,
                ItemName = i.Item?.Name ?? "",
                UnitId = i.UnitId,
                UnitName = i.Unit?.Name ?? "",
                QuantityRequired = i.QuantityRequired,
                QuantityEffective = i.QuantityEffective,
                LossPercentage = i.LossPercentage,
                Notes = i.Notes
            }).ToList()
        };

        return ApiResponse<ManufacturingOrderResponse>.Success(AppErrors.Success, response);
    }


    public async Task<ApiResponse<string>> UpdateAsync(
        int orderId,
        ManufacturingOrderRequest request,
        CancellationToken cancellationToken = default)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var order = await _unitOfWork.Repository<ManufacturingOrder>()
                .GetByIdAsync(orderId, cancellationToken);

            if (order == null)
                return ApiResponse<string>.Failure(new ErrorModel("أمر التصنيع غير موجود", AppStatusCode.NotFound));

            var product = await _unitOfWork.Repository<Product>()
                .GetByIdAsync(request.ProductId, cancellationToken);

            if (product == null)
                return ApiResponse<string>.Failure(new ErrorModel("المنتج غير موجود", AppStatusCode.NotFound));

            order.ProductId = request.ProductId;
            order.RequiredQuantity = request.RequiredQuantity;
            order.PlannedStartDate = request.PlannedStartDate;
            order.PlannedEndDate = request.PlannedEndDate;
            order.IsUrgent = request.IsUrgent;
            order.OrderStatus = request.OrderStatus;

            var itemsToRemove = order.ManufacturingOrderItems
                .Where(oi => !request.ManufacturingOrderItems.Any(r => r.ItemId == oi.ItemId))
                .ToList();

            foreach (var item in itemsToRemove)
            {
                _unitOfWork.Repository<ManufacturingOrderItem>().Remove(item);
            }

            foreach (var reqItem in request.ManufacturingOrderItems)
            {
                var existingItem = order.ManufacturingOrderItems
                    .FirstOrDefault(oi => oi.ItemId == reqItem.ItemId);

                if (existingItem != null)
                {
                    existingItem.UnitId = reqItem.UnitId;
                    existingItem.QuantityRequired = reqItem.QuantityRequired;
                    existingItem.LossPercentage = reqItem.LossPercentage;
                    existingItem.Notes = reqItem.Notes;
                    _unitOfWork.Repository<ManufacturingOrderItem>().Update(existingItem);
                }
                else
                {
                    var newItem = new ManufacturingOrderItem
                    {
                        ItemId = reqItem.ItemId,
                        UnitId = reqItem.UnitId,
                        QuantityRequired = reqItem.QuantityRequired,
                        LossPercentage = reqItem.LossPercentage,
                        Notes = reqItem.Notes,
                        ManufacturingOrderId = order.Id
                    };
                    await _unitOfWork.Repository<ManufacturingOrderItem>().AddAsync(newItem, cancellationToken);
                }
            }

            _unitOfWork.Repository<ManufacturingOrder>().Update(order);
            await _unitOfWork.CompleteAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            var response = new ManufacturingOrderResponse
            {
                Id = order.Id,
                ProductId = product.Id,
                ProductName = product.ProductName,
                RequiredQuantity = order.RequiredQuantity,
                ProducedQuantity = order.ProducedQuantity,
                IsUrgent = order.IsUrgent,
                OrderStatus = order.OrderStatus,
                PlannedStartDate = order.PlannedStartDate,
                PlannedEndDate = order.PlannedEndDate,
                ManufacturingOrderItems = order.ManufacturingOrderItems.Select(i => new ManufacturingOrderItemResponse
                {
                    Id = i.Id,
                    ItemId = i.ItemId,
                    ItemName = i.Item.Name,
                    UnitId = i.UnitId,
                    UnitName = i.Unit.Name,
                    QuantityRequired = i.QuantityRequired,
                    QuantityEffective = i.QuantityEffective,
                    LossPercentage = i.LossPercentage,
                    Notes = i.Notes
                }).ToList()
            };

            return ApiResponse<string>.Success(AppErrors.Success);
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Error updating Manufacturing Order");
            return ApiResponse<string>.Failure(new ErrorModel("حدث خطأ أثناء تحديث أمر التصنيع", AppStatusCode.Failed));
        }
    }

    public async Task<ApiResponse<string>> UpdateStatusAsync(
        int orderId,
        ManufacturingOrderStatus newStatus,
        CancellationToken cancellationToken = default)
    {
        var order = await _unitOfWork.Repository<ManufacturingOrder>()
            .GetByIdAsync(orderId, cancellationToken);

        if (order == null)
            return ApiResponse<string>.Failure(new ErrorModel("أمر التصنيع غير موجود", AppStatusCode.NotFound));

        var currentStatus = order.OrderStatus;

        if (!IsValidTransition(currentStatus, newStatus))
            return ApiResponse<string>.Failure(new ErrorModel(
                $"لا يمكن الانتقال من الحالة '{currentStatus}' إلى '{newStatus}'",
                AppStatusCode.Failed));

        order.OrderStatus = newStatus;

        _unitOfWork.Repository<ManufacturingOrder>().Update(order);
        await _unitOfWork.CompleteAsync(cancellationToken);

        return ApiResponse<string>.Success(AppErrors.Success);
    }

    //public async Task<ApiResponse<string> CompleteOperationAsync(int orderId, int operationId)
    //{
    //    var operationRepo = _unitOfWork.Repository<ManufacturingOrderOperation>();
    //    var orderRepo = _unitOfWork.Repository<ManufacturingOrder>();

    //    var order = await orderRepo.GetByIdAsync(orderId);
    //    if (order == null) return ApiResponse.Failure("أمر التصنيع غير موجود");

    //    var operation = await operationRepo.GetByIdAsync(operationId);
    //    if (operation == null) return ApiResponse.Failure("العملية غير موجودة");

    //    operation.Status = ManufacturingOperationStatus.Completed;
    //    operation.CompletedAt = DateTime.Now;
    //    operationRepo.Update(operation);

    //    var nextOperation = await operationRepo.FirstOrDefaultAsync(o =>
    //        o.ManufacturingOrderId == orderId &&
    //        o.Status == ManufacturingOperationStatus.Pending &&
    //        o.Sequence > operation.Sequence
    //    );

    //    if (nextOperation != null)
    //    {
    //        nextOperation.Status = ManufacturingOperationStatus.InProgress;
    //        nextOperation.StartedAt = DateTime.Now;
    //        operationRepo.Update(nextOperation);
    //    }
    //    else
    //    {
    //        order.OrderStatus = ManufacturingOrderStatus.Completed;
    //        orderRepo.Update(order);
    //    }

    //    await _unitOfWork.CompleteAsync();
    //}


    private bool IsValidTransition(ManufacturingOrderStatus current, ManufacturingOrderStatus next)
    {
        return current switch
        {
            ManufacturingOrderStatus.Draft => next is ManufacturingOrderStatus.Planned or ManufacturingOrderStatus.Cancelled,
            ManufacturingOrderStatus.Planned => next is ManufacturingOrderStatus.InProgress or ManufacturingOrderStatus.Cancelled,
            ManufacturingOrderStatus.InProgress => next is ManufacturingOrderStatus.Paused or ManufacturingOrderStatus.Completed or ManufacturingOrderStatus.Cancelled,
            ManufacturingOrderStatus.Paused => next is ManufacturingOrderStatus.InProgress or ManufacturingOrderStatus.Cancelled,
            ManufacturingOrderStatus.Completed => false, 
            ManufacturingOrderStatus.Cancelled => false,
            _ => false
        };
    }


    public async Task<ApiResponse<ManufacturingOrderOperationResponse>> CompleteOperationAsync(
        int orderId,
        int operationId,
        CompleteOperationRequest? request,
        CancellationToken cancellationToken = default)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var orderRepo = _unitOfWork.Repository<ManufacturingOrder>();
            var opRepo = _unitOfWork.Repository<ManufacturingOrderOperation>();

            var order = await orderRepo.Query(o => o.Id == orderId)
                .Include(o => o.Product)
                .Include(o => o.ManufacturingOrderItems)
                .FirstOrDefaultAsync(cancellationToken);

            if (order == null) return ApiResponse<ManufacturingOrderOperationResponse>.Failure(AppErrors.TransactionFailed);

            var operation = await opRepo.GetByIdAsync(operationId, cancellationToken);
            if (operation == null || operation.IsDeleted) return ApiResponse<ManufacturingOrderOperationResponse>.Failure(AppErrors.TransactionFailed);

            operation.Status = ManufacturingOperationStatus.Completed;
            operation.EndedAt = DateTime.Now;
            opRepo.Update(operation);

            var nextOp = await opRepo.Query(o => o.ManufacturingOrderId == orderId && o.Status == ManufacturingOperationStatus.Pending)
                .OrderBy(o => o.Sequence)
                .FirstOrDefaultAsync(cancellationToken);

            if (nextOp != null)
            {
                nextOp.Status = ManufacturingOperationStatus.InProgress;
                nextOp.StartedAt = DateTime.Now;
                opRepo.Update(nextOp);

                order.CurrentOperationName = nextOp.OperationName;
                orderRepo.Update(order);

                await _unitOfWork.CompleteAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return ApiResponse<ManufacturingOrderOperationResponse>.Success(AppErrors.Success);
            }

            if (request == null || !request.FinalStoreId.HasValue || !request.ActualQuantity.HasValue)
                return ApiResponse<ManufacturingOrderOperationResponse>.Failure(AppErrors.TransactionFailed);

            int finalStoreId = request.FinalStoreId.Value;
            decimal actualQty = request.ActualQuantity.Value;

            if (actualQty <= 0) return ApiResponse<ManufacturingOrderOperationResponse>.Failure(AppErrors.TransactionFailed);

            order.OrderStatus = ManufacturingOrderStatus.Completed;
            order.ActualEndDate = DateTime.Now;
            order.ProducedQuantity = actualQty;
            if (order.RequiredQuantity > 0 && actualQty > 0)
            {
                order.EfficiencyPercentage = (actualQty / order.RequiredQuantity) * 100;
            }
            orderRepo.Update(order);

            await _unitOfWork.CompleteAsync(cancellationToken);

            foreach (var item in order.ManufacturingOrderItems ?? Enumerable.Empty<ManufacturingOrderItem>())
            {
                item.Item = await _unitOfWork.Repository<Item>().GetByIdAsync(item.ItemId, cancellationToken);
            }

            decimal materialCost = order.ManufacturingOrderItems?.Sum(i => i.QuantityEffective * (i.Item?.AverageCost ?? 0)) ?? 0;
            decimal overhead = (order.OperatingExpenses) + (order.LaborCost);

            decimal totalCost = materialCost + overhead;
            decimal unitCost = totalCost / actualQty;

            var receipt = new ReceiptPermission
            {
                PermissionNumber = await GeneratePermissionNumber(cancellationToken),
                DocumentNumber = order.OrderNumber,
                PermissionDate = DateTime.Now,
                StoreId = finalStoreId,
                Type = ReceiptType.Manufacturing,
                Notes = $"إذن استلام منتج تام لأمر تصنيع رقم {order.OrderNumber}",
                Items = new List<ReceiptPermissionItem>
            {
                new ReceiptPermissionItem
                {
                    ItemId = order.Product.ItemId,
                    Quantity = actualQty,
                    UnitPrice = unitCost,
                    TotalPrice = unitCost * actualQty,
                    ProductionDate = DateTime.Now
                }
            },
                TotalAmount = unitCost * actualQty,
                PaidAmount = 0m,
                RemainingAmount = unitCost * actualQty
            };

            await _unitOfWork.Repository<ReceiptPermission>().AddAsync(receipt, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            foreach (var rItem in receipt.Items)
            {
                var item = await _unitOfWork.Repository<Item>().GetByIdAsync(rItem.ItemId, cancellationToken);
                if (item == null) continue;
                var existingBatchesCount = await _unitOfWork.Repository<ItemBatch>()
                        .Query(x => x.ItemId == item.Id &&
                                    x.ReceiptPermissionId != null &&
                                    x.ReceiptPermission!.PermissionDate!.Value.Month == receipt.PermissionDate!.Value.Month &&
                                    x.ReceiptPermission!.PermissionDate.Value.Year == receipt.PermissionDate!.Value.Year)
                        .CountAsync(cancellationToken);

                var seq = (existingBatchesCount + 1).ToString("D3");

                var mmYY = receipt.PermissionDate!.Value.ToString("MMyy");
                var expYY = (rItem.ExpiryDate?.Year ?? DateTime.Now.Year)
                            .ToString().Substring(2, 2);

                string CleanString(string name)
                {
                    return new string(name
                        .Where(c => char.IsLetterOrDigit(c) || c == '-' || c == '_')
                        .ToArray())
                        .Replace(" ", "-")
                        .ToLower();
                }
                var cleanedName = CleanString(item.Name);
                var batchNumber = $"{cleanedName}-{mmYY}-{expYY}-{seq}";

                var batch = new ItemBatch
                {
                    ItemId = item.Id,
                    BatchNumber = batchNumber,
                    StoreId = finalStoreId,
                    Quantity = rItem.Quantity,
                    RemainingQuantity = rItem.Quantity,
                    UnitCost = rItem.UnitPrice,
                    ProductionDate = rItem.ProductionDate,
                    ReceiptPermissionId = receipt.Id
                };

                await _unitOfWork.Repository<ItemBatch>().AddAsync(batch, cancellationToken);

                var lastAvg = await _unitOfWork.Repository<ItemAverageCost>()
                    .Query(x => x.ItemId == item.Id)
                    .OrderByDescending(x => x.AverageDate)
                    .FirstOrDefaultAsync(cancellationToken);

                decimal oldQty = (decimal)item.CurrentBalance;
                decimal oldCost = lastAvg?.AverageCost ?? 0;
                decimal weightedCost = (oldQty + rItem.Quantity == 0) ? rItem.UnitPrice : (oldQty * oldCost + rItem.Quantity * rItem.UnitPrice) / (oldQty + rItem.Quantity);

                await _unitOfWork.Repository<ItemAverageCost>().AddAsync(new ItemAverageCost
                {
                    ItemId = item.Id,
                    AverageCost = weightedCost,
                    AverageDate = DateTime.Now
                }, cancellationToken);

                item.CurrentBalance += (long)rItem.Quantity;
                item.AverageCost = weightedCost;
                _unitOfWork.Repository<Item>().Update(item);
            }

            await _unitOfWork.CompleteAsync(cancellationToken);

            var fgStore = await _unitOfWork.Repository<Store>().GetByIdAsync(finalStoreId, cancellationToken);
            if (fgStore == null) throw new Exception("Finished goods store not found");

            var settingsResult = await _settingsService.GetAsync(cancellationToken);
            var ProductionStoreAccountId = settingsResult.Result.ProductionStoreAccountId;
            var drFinal = new DailyRestriction
            {
                RestrictionNumber = await _dailyRestrictionService.GenerateRestrictionNumberAsync(cancellationToken),
                RestrictionDate = DateTime.Now,
                AccountingGuidance = AccountingGuidances.Stores,
                RestrictionType = RestrictionTypes.DoubleEntry,
                Description = $"قيد استلام منتج تام ناتج عن إتمام عملية التصنيع لأمر رقم {order.OrderNumber}",
                Details = new List<DailyRestrictionDetail>
            {
                new DailyRestrictionDetail
                {
                    AccountId = fgStore.AccountId,
                    Debit = receipt.TotalAmount,
                    Note = $"إضافة مخزون: {order.Product.ProductName}",
                    From = "التصنيع",
                    To = fgStore.Name
                },
                new DailyRestrictionDetail
                {
                    AccountId = ProductionStoreAccountId,
                    Credit = receipt.TotalAmount,
                    Note = $"تكلفة الإنتاج للمنتج التام",
                    From = fgStore.Name,
                    To = "التصنيع"
                }
            }
            };

            await _unitOfWork.Repository<DailyRestriction>().AddAsync(drFinal, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            receipt.DailyRestrictionId = drFinal.Id;
            _unitOfWork.Repository<ReceiptPermission>().Update(receipt);
            await _unitOfWork.CompleteAsync(cancellationToken);

            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            return ApiResponse<ManufacturingOrderOperationResponse>.Success(AppErrors.Success);
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Error completing operation");
            return ApiResponse<ManufacturingOrderOperationResponse>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<PagedResponse<ManufacturingOrderProgressResponse>>> GetAllOrdersWithProgressAsync(
    SearchRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var spec = new ManufacturingOrderWithProgressSpecification(request);
            var countSpec = new ManufacturingOrderWithProgressSpecification(request);
            countSpec.DisablePagination();

            var orders = await _unitOfWork.Repository<ManufacturingOrder>()
                .Query()
                .Include(o => o.Product)
                 .Include(o => o.Operations) 
                .OrderByDescending(o => o.Id)
                .ToListAsync(cancellationToken);
            var totalCount = await _unitOfWork.Repository<ManufacturingOrder>().CountBySpecAsync(countSpec, cancellationToken);

            var result = new List<ManufacturingOrderProgressResponse>();

            foreach (var order in orders)
            {
                var operations = order.Operations
                    .Where(o => !o.IsDeleted)
                    .OrderBy(o => o.Sequence)
                    .ToList();

                var currentOperation = operations.FirstOrDefault(o => o.Status == ManufacturingOperationStatus.InProgress);
                var nextOperation = operations.FirstOrDefault(o => o.Status == ManufacturingOperationStatus.Pending);

                var totalOps = operations.Count;
                var completedOps = operations.Count(o => o.Status == ManufacturingOperationStatus.Completed);
                var progressPercentage = totalOps == 0 ? 0 : (completedOps * 100) / totalOps;

                result.Add(new ManufacturingOrderProgressResponse
                {
                    CurrentOperationId = currentOperation?.Id ?? 0,
                    OrderId = order.Id,
                    OrderNumber = order.OrderNumber,
                    ProductName = order.Product?.ProductName,
                    Quantity = order.RequiredQuantity,
                    PlannedStartDate = order.PlannedStartDate,
                    PlannedEndDate = order.PlannedEndDate,
                    CurrentOperationName = currentOperation?.OperationName,
                    CurrentOperationStartTime = currentOperation?.StartedAt,
                    PreviousOperationEndTime = currentOperation?.EndedAt,
                    NextOperationName = nextOperation?.OperationName,
                    ProgressPercentage = progressPercentage,
                    OrderStatus = order.OrderStatus.ToString(),
                    Operations = operations.Select(o => new ManufacturingOrderOperationResponse
                    {
                        Id = o.Id,
                        OperationTemplateId = o.OperationId,
                        OperationName = o.OperationName,
                        Sequence = o.Sequence,
                        ExpectedHours = o.ExpectedHours,
                        Status = o.Status,
                        StartedAt = o.StartedAt,
                        EndedAt = o.EndedAt
                    }).ToList()
                });
            }

            var pagedResponse = new PagedResponse<ManufacturingOrderProgressResponse>(
                result, totalCount, request.PageNumber, request.PageSize);

            return ApiResponse<PagedResponse<ManufacturingOrderProgressResponse>>.Success(AppErrors.Success, pagedResponse);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching manufacturing orders with progress");
            return ApiResponse<PagedResponse<ManufacturingOrderProgressResponse>>.Failure(AppErrors.TransactionFailed);
        }
    }

    private async Task<string> GeneratePermissionNumber(CancellationToken cancellationToken)
    {
        var year = DateTime.Now.Year;
        var count = await _unitOfWork.Repository<ReceiptPermission>()
            .CountAsync(x => x.PermissionDate.HasValue && x.PermissionDate.Value.Year == year, cancellationToken);
        return $"MC-{year}-{(count + 1):D5}";
    }

    private async Task<string> GenerateManufacturingNumber(CancellationToken cancellationToken)
    {
        var year = DateTime.Now.Year;
        var count = await _unitOfWork.Repository<ManufacturingOrder>()
            .CountAsync(x => x.PlannedStartDate.HasValue && x.PlannedStartDate.Value.Year == year, cancellationToken);
        return $"MC-OR-{year}-{(count + 1):D5}";
    }

}
