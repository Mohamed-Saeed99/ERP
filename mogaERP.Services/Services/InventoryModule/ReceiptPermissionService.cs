using LinqKit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using mogaERP.Domain.Contracts.AccountingModule.DailyRestriction;
using mogaERP.Domain.Contracts.InventoryModule.ReceiptPermissions;
using mogaERP.Domain.Interfaces.AccountingModule;
using mogaERP.Domain.Interfaces.InventoryModule;
using OfficeOpenXml.Style;
using System.Security;

namespace mogaERP.Services.Services.InventoryModule;
public class ReceiptPermissionService(IUnitOfWork unitOfWork, IDailyRestrictionService dailyRestrictionService, ILogger<ReceiptPermissionService> logger) : IReceiptPermissionService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IDailyRestrictionService _dailyRestrictionService = dailyRestrictionService;
    private readonly ILogger<ReceiptPermissionService> _logger = logger;


    public async Task<ApiResponse<PartialDailyRestrictionResponse>> CreateAsync(ReceiptPermissionRequest request,
     CancellationToken cancellationToken = default)
    {
        try
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            var store = await _unitOfWork.Repository<Store>().GetByIdAsync(request.StoreId, cancellationToken);
            if (store is null)
                return ApiResponse<PartialDailyRestrictionResponse>.Failure(new ErrorModel("المخزن غير موجود", AppStatusCode.NotFound));

            var (targetId, targetName, targetAccountId) =
                await ResolveTargetAsync(request.ReceiptType, request.StoreId, request.TargetId, cancellationToken);
            
            if (targetId is null)
                return ApiResponse<PartialDailyRestrictionResponse>.Failure(new ErrorModel("الجهة المستلمة / الموردة غير موجودة", AppStatusCode.NotFound));

            var totalAmount = request.Items.Sum(i => i.TotalPrice);

            var permission = new ReceiptPermission
            {
                PermissionNumber = await GeneratePermissionNumber(cancellationToken),
                DocumentNumber = request.DocumentNumber,
                PermissionDate = request.PermissionDate,
                StoreId = request.StoreId,
                TargetId = targetId,
                Type = request.ReceiptType,
                PurchaseOrderId = request.PurchaseOrderId,
                Notes = request.Notes,
                Items = request.Items.Select(i => new ReceiptPermissionItem
                {
                    ItemId = i.ItemId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    TotalPrice = i.TotalPrice,
                    ProductionDate = i.ProductionDate,
                    ExpiryDate = i.ExpiryDate
                }).ToList(),

                TotalAmount = totalAmount,
                PaidAmount = 0,
                RemainingAmount = totalAmount,
                Payments = new List<ReceiptPayment>(),

            };

            await _unitOfWork.Repository<ReceiptPermission>().AddAsync(permission, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            if (request.PurchaseOrderId.HasValue)
            {
                var purchaseOrder = await _unitOfWork.Repository<PurchaseOrder>()
                    .GetByIdAsync(request.PurchaseOrderId.Value, cancellationToken);

                if (purchaseOrder != null)
                {
                    purchaseOrder.HasReceiptPermission = true;
                    _unitOfWork.Repository<PurchaseOrder>().Update(purchaseOrder);
                    await _unitOfWork.CompleteAsync(cancellationToken);
                }
            }

            foreach (var receiptItem in permission.Items)
            {
                var item = await _unitOfWork.Repository<Item>()
                    .GetByIdAsync(receiptItem.ItemId, cancellationToken);
                if (item == null) continue;

                var existingBatchesCount = await _unitOfWork.Repository<ItemBatch>()
                    .Query(x => x.ItemId == item.Id &&
                                x.ReceiptPermissionId != null &&
                                x.ReceiptPermission!.PermissionDate!.Value.Month == request.PermissionDate!.Value.Month &&
                                x.ReceiptPermission!.PermissionDate.Value.Year == request.PermissionDate!.Value.Year)
                    .CountAsync(cancellationToken);

                var seq = (existingBatchesCount + 1).ToString("D3");

                var mmYY = request.PermissionDate!.Value.ToString("MMyy");
                var expYY = (receiptItem.ExpiryDate?.Year ?? DateTime.Now.Year)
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
                    StoreId = request.StoreId,
                    BatchNumber = batchNumber,
                    Quantity = receiptItem.Quantity,
                    RemainingQuantity = receiptItem.Quantity,
                    UnitCost = receiptItem.UnitPrice,
                    ProductionDate = item.HasExpiryDate ? receiptItem.ProductionDate : null,
                    ExpiryDate = item.HasExpiryDate ? receiptItem.ExpiryDate : null,
                    IsOpeningBalance = false,
                    ReceiptPermissionId = permission.Id,
                    IsDeleted = false
                };

                await _unitOfWork.Repository<ItemBatch>().AddAsync(batch, cancellationToken);

                // Average cost logic
                var lastAverage = await _unitOfWork.Repository<ItemAverageCost>()
                    .Query(x => x.ItemId == item.Id)
                    .OrderByDescending(x => x.AverageDate)
                    .FirstOrDefaultAsync(cancellationToken);

                var oldQty = (decimal)item.CurrentBalance;
                var oldAvgCost = lastAverage?.AverageCost ?? 0m;

                var newQty = receiptItem.Quantity;
                var newPrice = receiptItem.UnitPrice;

                var totalQty = oldQty + newQty;
                var weightedCost = totalQty == 0
                    ? newPrice
                    : (oldQty * oldAvgCost + newQty * newPrice) / totalQty;

                var newAvgCost = new ItemAverageCost
                {
                    ItemId = item.Id,
                    AverageCost = weightedCost,
                    AverageDate = DateTime.Now,
                };

                await _unitOfWork.Repository<ItemAverageCost>().AddAsync(newAvgCost, cancellationToken);

                item.AverageCost = weightedCost;
                item.CurrentBalance += (long)newQty;

                _unitOfWork.Repository<Item>().Update(item);
            }
            await _unitOfWork.CompleteAsync(cancellationToken);
            
            var dailyRestriction = new DailyRestriction
            {
                RestrictionNumber = await _dailyRestrictionService.GenerateRestrictionNumberAsync(cancellationToken),
                RestrictionDate = request.PermissionDate,
                AccountingGuidance = AccountingGuidances.Stores,
                RestrictionType = RestrictionTypes.DoubleEntry,
                Description = $"قيد إذن استلام رقم {permission.PermissionNumber}",
                Details = new List<DailyRestrictionDetail>
                {
                    new()
                    {
                        AccountId = store.AccountId,
                        Debit = totalAmount,
                        Credit = 0,
                        Note = $"استلام بضاعة من {targetName} إلى {store.Name} (إذن رقم {permission.PermissionNumber})",
                        From = store.Name,
                        To = targetName,
                    },
                    new()
                    {
                        AccountId = targetAccountId,
                        Debit = 0,
                        Credit = totalAmount,
                        Note = $"استلام بضاعة من {targetName} إلى {store.Name} (إذن رقم {permission.PermissionNumber})",
                        From = store.Name,
                        To = targetName,
                    }
                }
            };

            await _unitOfWork.Repository<DailyRestriction>().AddAsync(dailyRestriction, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            permission.DailyRestrictionId = dailyRestriction.Id;
            _unitOfWork.Repository<ReceiptPermission>().Update(permission);
            await _unitOfWork.CompleteAsync(cancellationToken);

            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            var response = new PartialDailyRestrictionResponse
            {
                Id = permission.Id,
                Amount = totalAmount,
                From = targetName,
                To = store.Name,
                RestrictionDate = dailyRestriction?.RestrictionDate ?? request.PermissionDate,
                RestrictionNumber = dailyRestriction.RestrictionNumber,
                AccountingGuidanceName = dailyRestriction.AccountingGuidance.ToString(),
                Number = permission.PermissionNumber
            };

            return ApiResponse<PartialDailyRestrictionResponse>.Success(AppErrors.AddSuccess, response);
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Error creating receipt permission");
            return ApiResponse<PartialDailyRestrictionResponse>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            var permission = await _unitOfWork.Repository<ReceiptPermission>()
                .GetEntityWithSpecAsync(new ReceiptPermissionSpecification(id), cancellationToken);

            if (permission == null)
                return ApiResponse<string>.Failure(AppErrors.NotFound);

            permission.IsDeleted = !permission.IsDeleted;
            _unitOfWork.Repository<ReceiptPermission>().Update(permission);

            if (permission.DailyRestrictionId.HasValue)
            {
                var restriction = await _unitOfWork.Repository<DailyRestriction>()
                    .GetByIdAsync(permission.DailyRestrictionId.Value, cancellationToken);
                if (restriction != null)
                {
                    restriction.IsDeleted = permission.IsDeleted;
                    _unitOfWork.Repository<DailyRestriction>().Update(restriction);
                }
            }

            var batches = await _unitOfWork.Repository<ItemBatch>()
                .Query(b => b.ReceiptPermissionId == permission.Id)
                .ToListAsync(cancellationToken);

            foreach (var batch in batches)
            {
                var itemEntity = await _unitOfWork.Repository<Item>().GetByIdAsync(batch.ItemId, cancellationToken);
                if (itemEntity == null) continue;

                if (permission.IsDeleted)
                {
                    if (!batch.IsDeleted)
                    {
                        batch.IsDeleted = true;
                        itemEntity.CurrentBalance -= (long)batch.Quantity;
                        _unitOfWork.Repository<Item>().Update(itemEntity);
                        _unitOfWork.Repository<ItemBatch>().Update(batch);
                    }
                }
                else
                {
                    if (batch.IsDeleted)
                    {
                        batch.IsDeleted = false;
                        itemEntity.CurrentBalance += (long)batch.Quantity;
                        _unitOfWork.Repository<Item>().Update(itemEntity);
                        _unitOfWork.Repository<ItemBatch>().Update(batch);
                    }
                }
            }

            await _unitOfWork.CompleteAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.DeleteSuccess , "تم استرجاع الإذن بنجاح");
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<PagedResponse<ReceiptPermissionResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var spec = new ReceiptPermissionSpecification(request, true);

            var items = await _unitOfWork.Repository<ReceiptPermission>()
                .ListAsync(spec, cancellationToken);

            var countSpec = new ReceiptPermissionSpecification(request, true);
            countSpec.DisablePagination(); // To get the total count without pagination

            var totalItems = await _unitOfWork.Repository<ReceiptPermission>()
                .CountBySpecAsync(countSpec, cancellationToken);

            var list = new List<ReceiptPermissionResponse>();

            foreach (var rp in items)
            {
                // Resolve target dynamically for each permission
                (int? targetId, string targetName, int? targetAccountId) =
                    await ResolveTargetAsync(rp.Type, rp.StoreId, rp.TargetId, cancellationToken);

                var response = new ReceiptPermissionResponse
                {
                    Id = rp.Id,
                    PermissionNumber = rp.PermissionNumber,
                    DocumentNumber = rp.DocumentNumber,
                    PermissionDate = rp.PermissionDate,
                    StoreId = rp.StoreId,
                    StoreName = rp.Store?.Name,
                    TargetId = targetId,
                    TargetName = targetName,
                    Type = rp.Type.ToString(),
                    PurchaseOrderId = rp.PurchaseOrderId,
                    PurchaseOrderNumber = rp.PurchaseOrder?.OrderNumber,
                    TotalAmount = rp.TotalAmount,
                    IsPaid = rp.IsPaid,
                    PaidAmount = rp.PaidAmount,
                    RemainingAmount = rp.RemainingAmount,
                    IsDeleted = rp.IsDeleted,
                    Notes = rp.Notes,

                    Items = rp.Items.Select(i => new ReceiptPermissionItemResponse
                    {
                        ItemId = i.ItemId,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice,
                        TotalPrice = i.TotalPrice,
                        UnitId = i.Item?.UnitId,
                        ItemName = i.Item?.Name,
                        Unit = i.Item?.Unit?.Name,
                    }).ToList(),
                };

                list.Add(response);
            }

            var responsePaged = new PagedResponse<ReceiptPermissionResponse>(list, totalItems, request.PageNumber, request.PageSize);

            return ApiResponse<PagedResponse<ReceiptPermissionResponse>>.Success(AppErrors.Success, responsePaged);

        }
        catch (Exception)
        {
            return ApiResponse<PagedResponse<ReceiptPermissionResponse>>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<ReceiptPermissionResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var spec = new ReceiptPermissionSpecification(id);

            var permission = await _unitOfWork.Repository<ReceiptPermission>()
                .GetEntityWithSpecAsync(spec, cancellationToken);

            if (permission == null)
                return ApiResponse<ReceiptPermissionResponse>.Failure(AppErrors.NotFound);


            (int? targetId, string targetName, int? targetAccountId) =
                await ResolveTargetAsync(permission.Type, permission.StoreId, permission.TargetId, cancellationToken);

            var response = new ReceiptPermissionResponse
            {
                Id = permission.Id,
                PermissionNumber = permission.PermissionNumber,
                DocumentNumber = permission.DocumentNumber,
                PermissionDate = permission.PermissionDate,
                StoreId = permission.StoreId,
                StoreName = permission.Store?.Name,
                //SupplierId = permission.SupplierId,
                //SupplierName = permission.Supplier?.Name,
                TargetId = targetId,
                TargetName = targetName,
                Type = permission.Type.ToString(),
                PurchaseOrderId = permission.PurchaseOrderId,
                PurchaseOrderNumber = permission.PurchaseOrder?.OrderNumber,
                IsPaid = permission.IsPaid,
                Notes = permission.Notes,
                Items = permission.Items.Select(i => new ReceiptPermissionItemResponse
                {
                    ItemId = i.ItemId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    TotalPrice = i.TotalPrice,
                    UnitId = i.Item?.UnitId,
                    ItemName = i.Item?.Name,
                    Unit = i.Item?.Unit?.Name,
                }).ToList(),

                DailyRestriction = permission.DailyRestriction == null ? new PartialDailyRestrictionResponse() : new PartialDailyRestrictionResponse
                {
                    Id = permission.DailyRestriction.Id,
                    RestrictionNumber = permission.DailyRestriction.RestrictionNumber,
                    RestrictionDate = permission.DailyRestriction.RestrictionDate,
                    AccountingGuidanceName = permission.DailyRestriction.AccountingGuidance.ToString(),
                    Amount = permission.Items.Sum(i => i.TotalPrice),
                    From = permission.TargetId.HasValue ?
           await GetTargetNameByIdAsync(permission.TargetId.Value, permission.Type, cancellationToken)
           : "غير محدد",
                    To = permission.Store?.Name,
                    Number = permission.PermissionNumber
                },

                TotalAmount = permission.TotalAmount,
                PaidAmount = permission.PaidAmount,
                RemainingAmount = permission.RemainingAmount,
                Payments = permission.Payments.Select(p => new ReceiptPaymentResponse
                {
                    Amount = p.Amount,
                    PaymentDate = p.PaymentDate,
                    PaymentType = p.PaymentType.ToString(),
                    DocumentNumber = p.DocumentNumber
                }).ToList(),
            };
            return ApiResponse<ReceiptPermissionResponse>.Success(AppErrors.Success, response);
        }
        catch (Exception)
        {
            return ApiResponse<ReceiptPermissionResponse>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<string>> UpdateAsync(int id, ReceiptPermissionRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            var permission = await _unitOfWork.Repository<ReceiptPermission>()
                .GetEntityWithSpecAsync(new ReceiptPermissionSpecification(id), cancellationToken);

            if (permission == null)
                return ApiResponse<string>.Failure(AppErrors.NotFound);

            var store = await _unitOfWork.Repository<Store>().GetByIdAsync(request.StoreId, cancellationToken);
            if (store is null)
                return ApiResponse<string>.Failure(new ErrorModel("المخزن غير موجود", AppStatusCode.NotFound));

            var (targetId, targetName, targetAccountId) =
                await ResolveTargetAsync(request.ReceiptType, request.StoreId, request.TargetId, cancellationToken);

            if (targetId is null)
                return ApiResponse<string>.Failure(new ErrorModel("الجهة المستلمة / الموردة غير موجودة", AppStatusCode.NotFound));

            foreach (var oldItem in permission.Items)
            {
                var item = await _unitOfWork.Repository<Item>().GetByIdAsync(oldItem.ItemId, cancellationToken);
                if (item != null)
                {
                    item.CurrentBalance -= (long)oldItem.Quantity;

                    var lastAverage = await _unitOfWork.Repository<ItemAverageCost>()
                        .Query(x => x.ItemId == item.Id)
                        .OrderByDescending(x => x.AverageDate)
                        .FirstOrDefaultAsync(cancellationToken);

                    var oldQty = (decimal)item.CurrentBalance;
                    var oldAvgCost = lastAverage?.AverageCost ?? 0m;

                    item.AverageCost = oldQty > 0 ? oldAvgCost : 0m;

                    _unitOfWork.Repository<Item>().Update(item);
                }

                var oldBatch = await _unitOfWork.Repository<ItemBatch>()
                    .Query(b => b.ItemId == oldItem.ItemId && b.BatchNumber.Contains(permission.PermissionNumber.ToString()))
                    .FirstOrDefaultAsync(cancellationToken);

                if (oldBatch != null)
                {
                    oldBatch.IsDeleted = true;
                    _unitOfWork.Repository<ItemBatch>().Update(oldBatch);
                }
            }

            _unitOfWork.Repository<ReceiptPermissionItem>().RemoveRange(permission.Items);

            var totalAmount = request.Items.Sum(i => i.TotalPrice);
            permission.Items = request.Items.Select(i => new ReceiptPermissionItem
            {
                ItemId = i.ItemId,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                TotalPrice = i.TotalPrice,
                ProductionDate = i.ProductionDate,
                ExpiryDate = i.ExpiryDate
            }).ToList();

            foreach (var newItem in permission.Items)
            {
                var item = await _unitOfWork.Repository<Item>().GetByIdAsync(newItem.ItemId, cancellationToken);
                if (item == null) continue;

                var lastAverage = await _unitOfWork.Repository<ItemAverageCost>()
                    .Query(x => x.ItemId == item.Id)
                    .OrderByDescending(x => x.AverageDate)
                    .FirstOrDefaultAsync(cancellationToken);

                var oldQty = (decimal)item.CurrentBalance;
                var oldAvgCost = lastAverage?.AverageCost ?? 0m;

                var newQty = newItem.Quantity;
                var newPrice = newItem.UnitPrice;

                var totalQty = oldQty + newQty;
                var weightedCost = totalQty == 0 ? newPrice : (oldQty * oldAvgCost + newQty * newPrice) / totalQty;

                var newAvgCost = new ItemAverageCost
                {
                    ItemId = item.Id,
                    AverageCost = weightedCost,
                    AverageDate = DateTime.Now,
                };
                await _unitOfWork.Repository<ItemAverageCost>().AddAsync(newAvgCost, cancellationToken);

                item.AverageCost = weightedCost;
                item.CurrentBalance += (long)newQty;
                _unitOfWork.Repository<Item>().Update(item);

                var existingBatchesCount = await _unitOfWork.Repository<ItemBatch>()
                    .Query(x => x.ItemId == item.Id &&
                                x.ReceiptPermissionId != null &&
                                x.ReceiptPermission!.PermissionDate!.Value.Month == request.PermissionDate!.Value.Month &&
                                x.ReceiptPermission!.PermissionDate.Value.Year == request.PermissionDate!.Value.Year)
                    .CountAsync(cancellationToken);

                var seq = (existingBatchesCount + 1).ToString("D3");

                var mmYY = request.PermissionDate!.Value.ToString("MMyy");
                var expYY = (newItem.ExpiryDate?.Year ?? DateTime.Now.Year)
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

                var newBatch = new ItemBatch
                {
                    ItemId = item.Id,
                    BatchNumber = batchNumber,
                    StoreId = request.StoreId,
                    Quantity = newItem.Quantity,
                    RemainingQuantity = newItem.Quantity,
                    UnitCost = newItem.UnitPrice,
                    ProductionDate = newItem.ProductionDate,
                    ExpiryDate = newItem.ExpiryDate,
                    IsOpeningBalance = false,
                    IsDeleted = false
                };
                await _unitOfWork.Repository<ItemBatch>().AddAsync(newBatch, cancellationToken);
            }

            permission.DocumentNumber = request.DocumentNumber;
            permission.PermissionDate = request.PermissionDate;
            permission.StoreId = request.StoreId;
            permission.PurchaseOrderId = request.PurchaseOrderId;
            permission.Notes = request.Notes;
            permission.TotalAmount = totalAmount;
            permission.RemainingAmount = totalAmount;

            _unitOfWork.Repository<ReceiptPermission>().Update(permission);
            await _unitOfWork.CompleteAsync(cancellationToken);

            if (permission.DailyRestrictionId.HasValue)
            {
                var restriction = await _unitOfWork.Repository<DailyRestriction>()
                    .GetByIdAsync(permission.DailyRestrictionId.Value, cancellationToken);

                if (restriction != null)
                {
                    restriction.RestrictionDate = request.PermissionDate;
                    restriction.Description = $"تعديل إذن استلام رقم {permission.PermissionNumber}";
                    restriction.Details.ForEach(d =>
                    {
                        d.Debit = d.Debit > 0 ? totalAmount : 0;
                        d.Credit = d.Credit > 0 ? totalAmount : 0;
                    });
                    _unitOfWork.Repository<DailyRestriction>().Update(restriction);
                }
            }

            await _unitOfWork.CompleteAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Error updating receipt permission");
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }


    public async Task<ApiResponse<PartialDailyRestrictionResponse>> CreateWithoutRestrictionAsync(
        ReceiptPermissionRequest request,
        int? dailyRestrictionId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            var store = await _unitOfWork.Repository<Store>().GetByIdAsync(request.StoreId, cancellationToken);
            if (store is null)
                return ApiResponse<PartialDailyRestrictionResponse>.Failure(new ErrorModel("المخزن غير موجود", AppStatusCode.NotFound));

            var (targetId, targetName, targetAccountId) =
                await ResolveTargetAsync(request.ReceiptType, request.StoreId, request.TargetId, cancellationToken);

            if (targetId is null)
                return ApiResponse<PartialDailyRestrictionResponse>.Failure(new ErrorModel("الجهة المستلمة / الموردة غير موجودة", AppStatusCode.NotFound));

            var totalAmount = request.Items.Sum(i => i.TotalPrice);

            var permission = new ReceiptPermission
            {
                PermissionNumber = await GeneratePermissionNumber(cancellationToken),
                DocumentNumber = request.DocumentNumber,
                PermissionDate = request.PermissionDate,
                StoreId = request.StoreId,
                TargetId = targetId,
                Type = request.ReceiptType,
                PurchaseOrderId = request.PurchaseOrderId,
                Notes = request.Notes,
                Items = request.Items.Select(i => new ReceiptPermissionItem
                {
                    ItemId = i.ItemId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    TotalPrice = i.TotalPrice,
                    ProductionDate = i.ProductionDate,
                    ExpiryDate = i.ExpiryDate
                }).ToList(),
                TotalAmount = totalAmount,
                PaidAmount = 0,
                RemainingAmount = totalAmount,
                Payments = new List<ReceiptPayment>(),
                DailyRestrictionId = dailyRestrictionId
            };

            await _unitOfWork.Repository<ReceiptPermission>().AddAsync(permission, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            // ✅ الجزء الجديد - استعلام محسن للفاتورة الأصلية
            if (request.ReceiptType == ReceiptType.SalesReturn && request.TargetId.HasValue)
            {
                await ProcessSalesReturnItems(request, permission, cancellationToken);
            }
            else
            {
                // النظام العادي لاستلام الشراء والتحويل
                await ProcessNormalReceiptItems(request, permission, cancellationToken);
            }

            await _unitOfWork.CompleteAsync(cancellationToken);

            DailyRestriction dailyRestriction = null;
            if (dailyRestrictionId.HasValue)
            {
                dailyRestriction = await _unitOfWork.Repository<DailyRestriction>()
                    .GetByIdAsync(dailyRestrictionId.Value, cancellationToken);
            }

            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            var response = new PartialDailyRestrictionResponse
            {
                Id = permission.Id,
                Amount = totalAmount,
                From = targetName,
                To = store.Name,
                RestrictionDate = dailyRestriction?.RestrictionDate ?? request.PermissionDate,
                RestrictionNumber = dailyRestriction?.RestrictionNumber ?? string.Empty,
                AccountingGuidanceName = dailyRestriction?.AccountingGuidance.ToString() ?? string.Empty,
                Number = permission.PermissionNumber
            };

            return ApiResponse<PartialDailyRestrictionResponse>.Success(AppErrors.AddSuccess, response);
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Error creating receipt permission for return");
            return ApiResponse<PartialDailyRestrictionResponse>.Failure(AppErrors.TransactionFailed);
        }
    }

    // Helpers
    private async Task<string> GeneratePermissionNumber(CancellationToken cancellationToken)
    {
        var year = DateTime.Now.Year;
        var count = await _unitOfWork.Repository<ReceiptPermission>()
            .CountAsync(x => x.PermissionDate.HasValue && x.PermissionDate.Value.Year == year, cancellationToken);
        return $"MC-{year}-{(count + 1):D5}";
    }

    private async Task<(int? TargetId, string TargetName, int? accountId)> ResolveTargetAsync(
     ReceiptType type, int storeId, int? targetId, CancellationToken cancellationToken)
    {
        switch (type)
        {
            case ReceiptType.Supplier:
                var supplier = await _unitOfWork.Repository<Supplier>().GetByIdAsync(targetId ?? 0, cancellationToken);
                return supplier is not null ? (supplier.Id, supplier.Name, supplier.AccountId) : (null, string.Empty, null);

            case ReceiptType.StoreTransfer:
                var sourceStore = await _unitOfWork.Repository<Store>().GetByIdAsync(targetId ?? 0, cancellationToken);
                return sourceStore is not null ? (sourceStore.Id, sourceStore.Name, sourceStore.AccountId) : (null, string.Empty, null);

            case ReceiptType.Manufacturing:
                var store = await _unitOfWork.Repository<Store>().GetByIdAsync(storeId, cancellationToken);
                if (store != null)
                    return (store.Id, store.Name, store.AccountId);
                return (null, string.Empty, null);

            case ReceiptType.SalesReturn:
                var customer = await _unitOfWork.Repository<Customer>().GetByIdAsync(targetId ?? 0, cancellationToken);
                return customer is not null ? (customer.Id, customer.Name, customer.AccountId) : (null, string.Empty, null);


            case ReceiptType.SurplusFromStockCount:
                var storeIncrease = await _unitOfWork.Repository<Store>().GetByIdAsync(storeId, cancellationToken);
                return storeIncrease is not null ? (storeIncrease.Id, storeIncrease.Name, storeIncrease.AccountId) : (null, string.Empty, null);

            default:
                return (null, "N/A", null);
        }
    }

    private async Task<string> GetTargetNameByIdAsync(int targetId, ReceiptType type, CancellationToken cancellationToken)
    {
        return type switch
        {
            ReceiptType.SalesReturn => (await _unitOfWork.Repository<Customer>().GetByIdAsync(targetId, cancellationToken))?.Name ?? "عميل غير معروف",
            ReceiptType.StoreTransfer => (await _unitOfWork.Repository<Store>().GetByIdAsync(targetId, cancellationToken))?.Name ?? "مخزن غير معروف",
            ReceiptType.Supplier => (await _unitOfWork.Repository<Supplier>().GetByIdAsync(targetId, cancellationToken))?.Name ?? "مورد غير معروف",
            ReceiptType.SurplusFromStockCount => (await _unitOfWork.Repository<Store>().GetByIdAsync(targetId, cancellationToken))?.Name ?? "مخزن غير معروف",
            _ => "جهة غير معروفة"
        };
    }
    private async Task ProcessSalesReturnItems(ReceiptPermissionRequest request, ReceiptPermission permission, CancellationToken cancellationToken)
    {
        foreach (var receiptItem in permission.Items)
        {
            var item = await _unitOfWork.Repository<Item>().GetByIdAsync(receiptItem.ItemId, cancellationToken);
            if (item == null) continue;

            var originalInvoice = await _unitOfWork.Repository<Invoice>()
                .Query(i => i.CustomerId == request.TargetId &&
                           i.StoreId == request.StoreId &&
                           i.MaterialIssuePermissionId != null)
                .OrderByDescending(i => i.Date)
                .FirstOrDefaultAsync(cancellationToken);

            if (originalInvoice?.MaterialIssuePermissionId == null)
            {
                _logger.LogWarning("لا توجد فاتورة سابقة للعميل {CustomerId} في المخزن {StoreId} مع إذن صرف",
                    request.TargetId, request.StoreId);

                await ReturnToOldestBatches(item, receiptItem, request.StoreId, cancellationToken);
                await UpdateItemCostAndBalance(item, receiptItem, cancellationToken);
                continue;
            }

            var materialIssuePermission = await _unitOfWork.Repository<MaterialIssuePermission>()
                .Query(mip => mip.Id == originalInvoice.MaterialIssuePermissionId)
                .Include(mip => mip.Items)
                    .ThenInclude(mii => mii.Batches)
                    .ThenInclude(mib => mib.ItemBatch)
                .FirstOrDefaultAsync(cancellationToken);

            if (materialIssuePermission == null)
            {
                _logger.LogWarning("إذن الصرف {PermissionId} غير موجود", originalInvoice.MaterialIssuePermissionId);
                await ReturnToOldestBatches(item, receiptItem, request.StoreId, cancellationToken);
                await UpdateItemCostAndBalance(item, receiptItem, cancellationToken);
                continue;
            }

            var originalIssueItem = materialIssuePermission.Items
                .FirstOrDefault(mii => mii.ItemId == receiptItem.ItemId);

            if (originalIssueItem == null)
            {
                _logger.LogWarning("الصنف {ItemId} غير موجود في إذن الصرف الأصلي {PermissionId}",
                    receiptItem.ItemId, materialIssuePermission.Id);

                await ReturnToOldestBatches(item, receiptItem, request.StoreId, cancellationToken);
                await UpdateItemCostAndBalance(item, receiptItem, cancellationToken);
                continue;
            }

            var remainingQuantity = receiptItem.Quantity;

            foreach (var issueBatch in originalIssueItem.Batches.OrderByDescending(mib => mib.Id))
            {
                if (remainingQuantity <= 0) break;

                var originalBatch = issueBatch.ItemBatch;
                if (originalBatch != null && !originalBatch.IsDeleted && originalBatch.StoreId == request.StoreId)
                {
                    var maxCanReturn = issueBatch.Quantity;
                    var quantityToReturn = Math.Min(remainingQuantity, maxCanReturn);

                    if (quantityToReturn > 0)
                    {
                        originalBatch.RemainingQuantity += quantityToReturn;
                        remainingQuantity -= quantityToReturn;
                        _unitOfWork.Repository<ItemBatch>().Update(originalBatch);

                        _logger.LogInformation("تم إرجاع {Quantity} للباتش الأصلي {BatchId} ({BatchNumber}) من إذن الصرف {PermissionId}",
                            quantityToReturn, originalBatch.Id, originalBatch.BatchNumber, materialIssuePermission.Id);
                    }
                }
            }

            if (remainingQuantity > 0)
            {
                _logger.LogWarning("كمية مرتجعة {RemainingQty} لم تجد باتشات أصلية، سيتم إرجاعها للباتشات القديمة", remainingQuantity);

                var remainingReceiptItem = new ReceiptPermissionItem
                {
                    ItemId = receiptItem.ItemId,
                    Quantity = remainingQuantity,
                    UnitPrice = receiptItem.UnitPrice,
                    TotalPrice = remainingQuantity * receiptItem.UnitPrice
                };

                await ReturnToOldestBatches(item, remainingReceiptItem, request.StoreId, cancellationToken);
            }

            await UpdateItemCostAndBalance(item, receiptItem, cancellationToken);
        }
    }

    private async Task ProcessNormalReceiptItems(ReceiptPermissionRequest request, ReceiptPermission permission, CancellationToken cancellationToken)
    {
        foreach (var receiptItem in permission.Items)
        {
            var item = await _unitOfWork.Repository<Item>().GetByIdAsync(receiptItem.ItemId, cancellationToken);
            if (item == null) continue;

            await CreateNewBatchForItem(item, receiptItem, request.StoreId, permission.Id, cancellationToken);
            await UpdateItemCostAndBalance(item, receiptItem, cancellationToken);
        }
    }

    private async Task ReturnToOldestBatches(Item item, ReceiptPermissionItem receiptItem, int storeId, CancellationToken cancellationToken)
    {
        var oldestBatches = await _unitOfWork.Repository<ItemBatch>()
            .Query(b => b.ItemId == item.Id &&
                       b.StoreId == storeId &&
                       !b.IsDeleted)
            .OrderBy(b => b.Id)
            .ToListAsync(cancellationToken);

        if (!oldestBatches.Any())
        {
            throw new Exception($"لا توجد دفعات متاحة للصنف {item.Name} في المخزن {storeId}");
        }

        var remainingQuantity = receiptItem.Quantity;

        foreach (var batch in oldestBatches)
        {
            if (remainingQuantity <= 0) break;

            var quantityToReturn = Math.Min(remainingQuantity, batch.Quantity - batch.RemainingQuantity);

            if (quantityToReturn > 0)
            {
                batch.RemainingQuantity += quantityToReturn;
                remainingQuantity -= quantityToReturn;
                _unitOfWork.Repository<ItemBatch>().Update(batch);

                _logger.LogInformation("تم إرجاع {Quantity} للباتش القديم {BatchId} ({BatchNumber})",
                    quantityToReturn, batch.Id, batch.BatchNumber);
            }
        }

        if (remainingQuantity > 0)
        {
            throw new Exception($"الكمية المرتجعة ({receiptItem.Quantity}) تتجاوز السعة المتاحة في الدفعات للصنف {item.Name}");
        }
    }

    private async Task UpdateItemCostAndBalance(Item item, ReceiptPermissionItem receiptItem, CancellationToken cancellationToken)
    {
        var lastAverage = await _unitOfWork.Repository<ItemAverageCost>()
            .Query(x => x.ItemId == item.Id)
            .OrderByDescending(x => x.AverageDate)
            .FirstOrDefaultAsync(cancellationToken);

        var oldQty = (decimal)item.CurrentBalance;
        var oldAvgCost = lastAverage?.AverageCost ?? 0m;

        var newQty = receiptItem.Quantity;
        var newPrice = receiptItem.UnitPrice;

        var totalQty = oldQty + newQty;
        var weightedCost = totalQty == 0 ? newPrice : (oldQty * oldAvgCost + newQty * newPrice) / totalQty;

        var newAvgCost = new ItemAverageCost
        {
            ItemId = item.Id,
            AverageCost = weightedCost,
            AverageDate = DateTime.Now,
        };
        await _unitOfWork.Repository<ItemAverageCost>().AddAsync(newAvgCost, cancellationToken);

        item.AverageCost = weightedCost;
        item.CurrentBalance += (long)newQty;
        _unitOfWork.Repository<Item>().Update(item);
    }

    private async Task CreateNewBatchForItem(Item item, ReceiptPermissionItem receiptItem, int storeId, int permissionId, CancellationToken cancellationToken)
    {
        var existingBatchesCount = await _unitOfWork.Repository<ItemBatch>()
            .Query(x => x.ItemId == item.Id &&
                       x.ReceiptPermissionId != null &&
                       x.ReceiptPermission!.PermissionDate!.Value.Month == DateTime.Now.Month &&
                       x.ReceiptPermission!.PermissionDate.Value.Year == DateTime.Now.Year)
            .CountAsync(cancellationToken);

        var seq = (existingBatchesCount + 1).ToString("D3");
        var mmYY = DateTime.Now.ToString("MMyy");

        string CleanString(string name)
        {
            return new string(name
                .Where(c => char.IsLetterOrDigit(c) || c == '-' || c == '_')
                .ToArray())
                .Replace(" ", "-")
                .ToLower();
        }

        var cleanedName = CleanString(item.Name);
        var batchNumber = $"{cleanedName}-{mmYY}-{seq}";

        var batch = new ItemBatch
        {
            ItemId = item.Id,
            StoreId = storeId,
            BatchNumber = batchNumber,
            Quantity = receiptItem.Quantity,
            RemainingQuantity = receiptItem.Quantity,
            UnitCost = receiptItem.UnitPrice,
            ProductionDate = item.HasExpiryDate ? receiptItem.ProductionDate : null,
            ExpiryDate = item.HasExpiryDate ? receiptItem.ExpiryDate : null,
            IsOpeningBalance = false,
            ReceiptPermissionId = permissionId,
            IsDeleted = false
        };

        await _unitOfWork.Repository<ItemBatch>().AddAsync(batch, cancellationToken);
    }

    public async Task<ApiResponse<ReceiptPermission>> CreateReceiptPermissionWithoutRestrictionAsync(ReceiptPermissionRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var store = await _unitOfWork.Repository<Store>().GetByIdAsync(request.StoreId, cancellationToken);
            if (store == null)
                return ApiResponse<ReceiptPermission>.Failure(
                    new ErrorModel("المخزن غير موجود", AppStatusCode.NotFound));

            var (targetId, targetName, targetAccountId) =
                await ResolveTargetAsync(request.ReceiptType, request.StoreId, request.TargetId, cancellationToken);

            if (targetId == null)
                return ApiResponse<ReceiptPermission>.Failure(
                    new ErrorModel("الجهة المستلمة / الموردة غير موجودة", AppStatusCode.NotFound));

            var totalAmount = request.Items.Sum(i => i.TotalPrice);

            var permission = new ReceiptPermission
            {
                PermissionNumber = await GeneratePermissionNumber(cancellationToken),
                DocumentNumber = request.DocumentNumber,
                PermissionDate = request.PermissionDate,
                StoreId = request.StoreId,
                TargetId = targetId,
                Type = request.ReceiptType,
                PurchaseOrderId = request.PurchaseOrderId,
                Notes = request.Notes,
                Items = request.Items.Select(i => new ReceiptPermissionItem
                {
                    ItemId = i.ItemId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    TotalPrice = i.TotalPrice,
                    ProductionDate = i.ProductionDate,
                    ExpiryDate = i.ExpiryDate
                }).ToList(),
                TotalAmount = totalAmount,
                PaidAmount = 0,
                RemainingAmount = totalAmount,
                Payments = new List<ReceiptPayment>(),
                DailyRestrictionId = null
            };

            await _unitOfWork.Repository<ReceiptPermission>().AddAsync(permission, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            foreach (var receiptItem in permission.Items)
            {
                var item = await _unitOfWork.Repository<Item>()
                    .GetByIdAsync(receiptItem.ItemId, cancellationToken);
                if (item == null)
                    continue;

                var existingBatchesCount = await _unitOfWork.Repository<ItemBatch>()
                    .Query(x => x.ItemId == item.Id &&
                                x.ReceiptPermissionId != null &&
                                x.ReceiptPermission!.PermissionDate!.Value.Month == request.PermissionDate!.Value.Month &&
                                x.ReceiptPermission!.PermissionDate.Value.Year == request.PermissionDate!.Value.Year)
                    .CountAsync(cancellationToken);

                var seq = (existingBatchesCount + 1).ToString("D3");
                var mmYY = request.PermissionDate!.Value.ToString("MMyy");
                var expYY = (receiptItem.ExpiryDate?.Year ?? DateTime.Now.Year)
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
                    StoreId = request.StoreId,
                    BatchNumber = batchNumber,
                    Quantity = receiptItem.Quantity,
                    RemainingQuantity = receiptItem.Quantity,
                    UnitCost = receiptItem.UnitPrice,
                    ProductionDate = item.HasExpiryDate ? receiptItem.ProductionDate : null,
                    ExpiryDate = item.HasExpiryDate ? receiptItem.ExpiryDate : null,
                    IsOpeningBalance = false,
                    ReceiptPermissionId = permission.Id,
                    IsDeleted = false
                };

                await _unitOfWork.Repository<ItemBatch>().AddAsync(batch, cancellationToken);

                var lastAverage = await _unitOfWork.Repository<ItemAverageCost>()
                    .Query(x => x.ItemId == item.Id)
                    .OrderByDescending(x => x.AverageDate)
                    .FirstOrDefaultAsync(cancellationToken);

                var oldQty = (decimal)item.CurrentBalance;
                var oldAvgCost = lastAverage?.AverageCost ?? 0m;
                var newQty = receiptItem.Quantity;
                var newPrice = receiptItem.UnitPrice;

                var totalQty = oldQty + newQty;
                var weightedCost = totalQty == 0
                    ? newPrice
                    : (oldQty * oldAvgCost + newQty * newPrice) / totalQty;

                var newAvgCost = new ItemAverageCost
                {
                    ItemId = item.Id,
                    AverageCost = weightedCost,
                    AverageDate = DateTime.Now,
                };

                await _unitOfWork.Repository<ItemAverageCost>().AddAsync(newAvgCost, cancellationToken);

                // تحديث الصنف
                item.AverageCost = weightedCost;
                item.CurrentBalance += (long)newQty;
                _unitOfWork.Repository<Item>().Update(item);
            }

            await _unitOfWork.CompleteAsync(cancellationToken);

            return ApiResponse<ReceiptPermission>.Success(AppErrors.AddSuccess, permission);
        }
        catch (Exception ex)
        {
            return ApiResponse<ReceiptPermission>.Failure(
                new ErrorModel($"خطأ في إنشاء إذن استلام: {ex.Message}", AppStatusCode.Failed));
        }
    }
}
