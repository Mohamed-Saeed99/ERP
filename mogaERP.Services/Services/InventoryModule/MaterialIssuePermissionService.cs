using Microsoft.Extensions.Logging;
using mogaERP.Domain.Contracts.AccountingModule.DailyRestriction;
using mogaERP.Domain.Contracts.InventoryModule.MaterialIssues;
using mogaERP.Domain.Contracts.InventoryModule.ReceiptPermissions;
using mogaERP.Domain.Entities;
using mogaERP.Domain.Extensions;
using mogaERP.Domain.Interfaces.AccountingModule;
using mogaERP.Domain.Interfaces.InventoryModule;
using mogaERP.Domain.Interfaces.SettingsModule;
namespace mogaERP.Services.Services.InventoryModule;
public class MaterialIssuePermissionService(
    IUnitOfWork unitOfWork,
    IDailyRestrictionService dailyRestrictionService,
    IInventoryMonitoringService inventoryMonitoringService,
    IReceiptPermissionService receiptPermissionService,
        ISettingsService settingsService,

    ILogger<MaterialIssuePermissionService> logger) : IMaterialIssuePermissionService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IDailyRestrictionService _dailyRestrictionService = dailyRestrictionService;
    private readonly IInventoryMonitoringService _inventoryMonitoringService = inventoryMonitoringService;
    private readonly IReceiptPermissionService _receiptPermissionService = receiptPermissionService;
    private readonly ILogger<MaterialIssuePermissionService> _logger = logger;
    private readonly ISettingsService _settingsService = settingsService;

    public async Task<ApiResponse<MaterialIssuePermissionToReturnResponse>> CreateAsyncV2(MaterialIssuePermissionRequest request, DailyRestriction? dailyRestrictionRequest, CancellationToken cancellationToken = default)
    {
        try
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            if (!Enum.TryParse<MaterialIssueType>(request.Type, true, out var issueType))
                return ApiResponse<MaterialIssuePermissionToReturnResponse>.Failure(AppErrors.InvalidType, new());

            var store = await _unitOfWork.Repository<Store>().GetByIdAsync(request.StoreId, cancellationToken);
            if (store is null)
                return ApiResponse<MaterialIssuePermissionToReturnResponse>.Failure(AppErrors.NotFound, new());

            var (targetId, targetName, targetAccountId) = await ResolveTargetAsync(issueType, request.StoreId, request.TargetId, cancellationToken);
            
            if (targetId is null && issueType != MaterialIssueType.Manufacturing)
                return ApiResponse<MaterialIssuePermissionToReturnResponse>.Failure(AppErrors.NotFound, new());

            foreach (var reqItem in request.Items)
            {
                var item = await _unitOfWork.Repository<Item>().GetByIdAsync(reqItem.ItemId, cancellationToken);
                if (item == null)
                    return ApiResponse<MaterialIssuePermissionToReturnResponse>.Failure(new ErrorModel($"الصنف رقم {reqItem.ItemId} غير موجود", AppStatusCode.NotFound), new());

                if (reqItem.Quantity > item.CurrentBalance)
                    return ApiResponse<MaterialIssuePermissionToReturnResponse>.Failure(new ErrorModel($"الكمية المطلوبة ({reqItem.Quantity}) للصنف '{item.Name}' أكبر من الرصيد الحالي ({item.CurrentBalance})", AppStatusCode.Failed), new());
            }

            var permission = new MaterialIssuePermission
            {
                PermissionNumber = await GeneratePermissionNumber(cancellationToken),
                PermissionDate = request.PermissionDate,
                Notes = request.Notes,
                Type = issueType,
                TargetId = targetId,
                DisbursementRequestId = request.DisbursementRequestId,
                StoreId = request.StoreId,
                Items = request.Items.Select(i => new MaterialIssueItem
                {
                    ItemId = i.ItemId,
                    Unit = i.Unit,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    TotalPrice = (i.UnitPrice * i.Quantity),
                }).ToList(),
            };

            await _unitOfWork.Repository<MaterialIssuePermission>().AddAsync(permission, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            foreach (var issueItem in permission.Items)
            {
                var item = await _unitOfWork.Repository<Item>().GetByIdAsync(issueItem.ItemId, cancellationToken);
                if (item == null)
                    return ApiResponse<MaterialIssuePermissionToReturnResponse>.Failure(new ErrorModel($"الصنف رقم {issueItem.ItemId} غير موجود", AppStatusCode.NotFound), new());

                if (issueItem.Quantity > item.CurrentBalance)
                    return ApiResponse<MaterialIssuePermissionToReturnResponse>.Failure(new ErrorModel($"الكمية المطلوبة ({issueItem.Quantity}) للصنف '{item.Name}' أكبر من الرصيد الحالي ({item.CurrentBalance})", AppStatusCode.Failed), new());

                decimal qtyToIssue = issueItem.Quantity;
                decimal totalIssueCost = 0m;

                var batches = await _unitOfWork.Repository<ItemBatch>()
                    .Query(b => b.ItemId == item.Id
                             && b.StoreId == request.StoreId
                             && b.RemainingQuantity > 0
                             && (b.IsDeleted == false || b.IsDeleted == null))
                    .OrderBy(b => b.ExpiryDate ?? DateTime.MaxValue) // FEFO
                    .ThenBy(b => b.Id)
                    .ToListAsync(cancellationToken);

                _logger.LogInformation("Batches fetched for Item {ItemId}: {Batches}",
                    item.Id,
                    string.Join(", ", batches.Select(b => $"{b.Id}:{b.RemainingQuantity}")));

                foreach (var batch in batches)
                {
                    if (qtyToIssue <= 0) break;

                    var takeQty = Math.Min(qtyToIssue, batch.RemainingQuantity);

                    batch.RemainingQuantity -= takeQty;
                    qtyToIssue -= takeQty;
                    totalIssueCost += takeQty * batch.UnitCost;

                    var issueBatch = new MaterialIssueBatch
                    {
                        MaterialIssueItemId = issueItem.Id,
                        ItemBatchId = batch.Id,
                        BatchNumber = batch.BatchNumber, 
                        Quantity = takeQty,
                        UnitCost = batch.UnitCost
                    };

                    await _unitOfWork.Repository<MaterialIssueBatch>().AddAsync(issueBatch, cancellationToken);
                    _unitOfWork.Repository<ItemBatch>().Update(batch);
                }

                if (qtyToIssue > 0)
                    return ApiResponse<MaterialIssuePermissionToReturnResponse>.Failure(new ErrorModel($"لا توجد كمية كافية للصنف '{item.Name}'", AppStatusCode.Failed), new());

                var unitCost = totalIssueCost / issueItem.Quantity;

                issueItem.UnitPrice = unitCost;
                issueItem.TotalPrice = totalIssueCost;

                item.CurrentBalance -= (long)issueItem.Quantity;

                //if (item.RemainingAmount.HasValue)
                //{
                //    item.RemainingAmount -= totalIssueCost;
                //}

                _unitOfWork.Repository<Item>().Update(item);

                // send notification if stock below limit
                await _inventoryMonitoringService.CheckItemStockAsync(item.Id, cancellationToken);
            }

            await _unitOfWork.CompleteAsync(cancellationToken);

            decimal totalAmount = permission.Items.Sum(i => i.TotalPrice);

            DailyRestriction dailyRestriction;
            if (dailyRestrictionRequest != null)
            {
                dailyRestriction = dailyRestrictionRequest;
                dailyRestriction.RestrictionNumber = await _dailyRestrictionService.GenerateRestrictionNumberAsync(cancellationToken);
                dailyRestriction.RestrictionDate = request.PermissionDate;
                dailyRestriction.Description = $"قيد إذن صرف مواد رقم {permission.PermissionNumber} - {issueType.GetArabicValue()}";
                dailyRestriction.AccountingGuidance = AccountingGuidances.Stores;
            }
            else
            {
                dailyRestriction = new DailyRestriction
                {
                    RestrictionNumber = await _dailyRestrictionService.GenerateRestrictionNumberAsync(cancellationToken),
                    RestrictionDate = request.PermissionDate,
                    RestrictionType = RestrictionTypes.DoubleEntry,
                    AccountingGuidance = AccountingGuidances.Stores,
                    Description = $"قيد إذن صرف مواد رقم {permission.PermissionNumber} - {issueType.GetArabicValue()}",
                    Details = new List<DailyRestrictionDetail>
                    {
                        new()
                        {
                            AccountId = targetAccountId,
                            Debit = totalAmount,
                            Credit = 0,
                            Note = $"صرف {issueType.GetArabicValue()} من إذن صرف مواد رقم {permission.PermissionNumber}",
                            From = store.Name,
                            To = issueType == MaterialIssueType.Sales ? "تكلفة البضاعة المباعة" : targetName,
                        },
                        new()
                        {
                            AccountId = store.AccountId,
                            Debit = 0,
                            Credit = totalAmount,
                            Note = $"صرف {issueType.GetArabicValue()} من إذن صرف مواد رقم {permission.PermissionNumber}",
                            From = targetName,
                            To = issueType == MaterialIssueType.Sales ? "تكلفة البضاعة المباعة" : targetName,
                        }
                    }
                };
            }

            await _unitOfWork.Repository<DailyRestriction>().AddAsync(dailyRestriction, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            permission.DailyRestrictionId = dailyRestriction.Id;
            _unitOfWork.Repository<MaterialIssuePermission>().Update(permission);
            await _unitOfWork.CompleteAsync(cancellationToken);
            
            if (issueType == MaterialIssueType.Transfer)
            {
                var receiptRequest = new ReceiptPermissionRequest
                {
                    DocumentNumber = permission.PermissionNumber,
                    StoreId = targetId.Value,
                    TargetId = store.Id,
                    ReceiptType = ReceiptType.StoreTransfer,
                    PurchaseOrderId = null,
                    PermissionDate = request.PermissionDate,
                    Notes = $"استلام تلقائي مقابل إذن صرف رقم {permission.PermissionNumber}",
                    Items = permission.Items.Select(i => new ReceiptPermissionItemRequest
                    {
                        ItemId = i.ItemId,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice,
                        TotalPrice = i.TotalPrice,
                        ProductionDate = null,
                        ExpiryDate = null
                    }).ToList()
                };

                var receiptResult = await _receiptPermissionService.CreateAsync(receiptRequest, cancellationToken);

                if (!receiptResult.IsSuccess)
                {
                    await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                    return ApiResponse<MaterialIssuePermissionToReturnResponse>.Failure(
                        new ErrorModel("فشل إنشاء إذن الاستلام المرتبط بالتحويل", AppStatusCode.Failed),
                        new()
                    );
                }
            }
            else
            {
                _logger.LogInformation("No receipt permission created as the issue type is not Transfer.");
            }

            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            var response = new MaterialIssuePermissionToReturnResponse
            {
                Id = permission.Id,
                Number = permission.PermissionNumber,
                StoreName = store.Name,
                TargetName = targetName,
                DailyRestriction = new PartialDailyRestrictionResponse
                {
                    Id = permission.Id,
                    Amount = totalAmount,
                    From = store.Name,
                    To = targetName,
                    RestrictionDate = dailyRestriction.RestrictionDate,
                    RestrictionNumber = dailyRestriction.RestrictionNumber,
                    Number = permission.PermissionNumber
                }
            };

            return ApiResponse<MaterialIssuePermissionToReturnResponse>.Success(AppErrors.AddSuccess, response);
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Error creating material issue permission");
            return ApiResponse<MaterialIssuePermissionToReturnResponse>.Failure(AppErrors.TransactionFailed, new());
        }
    }

    public async Task<ApiResponse<PagedResponse<MaterialIssuePermissionResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default)
    {
        var spec = new MaterialIssuePermissionSpecification(request);

        var issuePermissions = await _unitOfWork.Repository<MaterialIssuePermission>()
            .ListAsync(spec, cancellationToken);

        var totalSpec = new MaterialIssuePermissionSpecification(request);
        totalSpec.DisablePagination();

        var totalCount = await _unitOfWork.Repository<MaterialIssuePermission>()
            .CountBySpecAsync(totalSpec, cancellationToken);

        var data = new List<MaterialIssuePermissionResponse>();

        foreach (var x in issuePermissions)
        {
            var (targetId, targetName, targetAccountId) = await ResolveTargetAsync(x.Type, x.StoreId, x.TargetId, cancellationToken);


            data.Add(new MaterialIssuePermissionResponse
            {
                Id = x.Id,
                PermissionNumber = x.PermissionNumber,
                DocumentNumber = x.DocumentNumber,
                PermissionDate = x.PermissionDate,
                StoreId = x.StoreId,
                StoreName = x.Store.Name,
                Notes = x.Notes,
                Type = x.Type.ToString(),
                TargetId = x.TargetId,
                TargetName = targetName,
                IsDeleted = x.IsDeleted,
                IsAutoIssue = x.IsAutoIssue,
                Items = x.Items.Select(i => new MaterialIssueItemResponse
                {
                    ItemId = i.ItemId,
                    ItemName = i.Item.Name,
                    Unit = i.Unit,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    TotalPrice = i.TotalPrice
                }).ToList(),

                DisbursementRequestId = x.DisbursementRequestId,
                DisbursementRequestNumber = x.DisbursementRequest?.Number ?? "",
            });
        }

        var pagedResponse = new PagedResponse<MaterialIssuePermissionResponse>(data, totalCount, request.PageNumber, request.PageSize);

        return ApiResponse<PagedResponse<MaterialIssuePermissionResponse>>.Success(AppErrors.Success, pagedResponse);
    }

    public async Task<ApiResponse<MaterialIssuePermissionResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var spec = new MaterialIssuePermissionSpecification(id);

        var permission = await _unitOfWork.Repository<MaterialIssuePermission>()
            .GetEntityWithSpecAsync(spec, cancellationToken);

        if (permission == null)
            return ApiResponse<MaterialIssuePermissionResponse>.Failure(AppErrors.NotFound, null);

        var (targetId, targetName, targetAccountId) = await ResolveTargetAsync(permission.Type, permission.StoreId, permission.TargetId, cancellationToken);

        decimal totalAmount = permission.Items?.Sum(i => i.TotalPrice) ?? 0;

        var response = new MaterialIssuePermissionResponse
        {
            Id = permission.Id,
            PermissionNumber = permission.PermissionNumber,
            DocumentNumber = permission.DocumentNumber,
            PermissionDate = permission.PermissionDate,
            StoreId = permission.StoreId,
            StoreName = permission.Store?.Name ?? "",
            Type = permission.Type.ToString() ?? null,
            TargetId = permission.TargetId,
            TargetName = targetName,
            Notes = permission.Notes ?? "",
            IsAutoIssue = permission.IsAutoIssue,
            Items = permission.Items?.Select(i => new MaterialIssueItemResponse
            {
                ItemId = i.ItemId,
                ItemName = i.Item?.Name ?? "",
                Unit = i.Unit,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                TotalPrice = i.TotalPrice
            }).ToList() ?? new List<MaterialIssueItemResponse>(),

            DisbursementRequestId = permission.DisbursementRequestId,
            DisbursementRequestNumber = permission.DisbursementRequest?.Number ?? "",

            DailyRestriction = permission.DailyRestriction != null ? new PartialDailyRestrictionResponse
            {
                Id = permission.DailyRestriction.Id,
                RestrictionNumber = permission.DailyRestriction.RestrictionNumber,
                RestrictionDate = permission.DailyRestriction.RestrictionDate,
                AccountingGuidanceName = permission.DailyRestriction.AccountingGuidance.ToString(),
                Amount = totalAmount,
                From = permission.Store?.Name ?? "",
                To = targetName,
                Number = permission.PermissionNumber,
                Details = permission.DailyRestriction.Details?.Select(d => new DailyRestrictionDetailResponse
                {
                    Id = d.Id,
                    AccountId = d.AccountId,
                    AccountName = d.Account?.NameAR ?? d.Account?.NameEN,
                    CostCenterId = d.CostCenterId,
                    Debit = d.Debit,
                    Credit = d.Credit,
                    Note = d.Note,
                }).ToList() ?? [],
            } : new(),

            CreatedById = permission.CreatedById,
            UpdatedById = permission.UpdatedById,
            CreatedBy = permission.CreatedBy?.UserName ?? "",
            UpdatedBy = permission.UpdatedBy?.UserName ?? "",
            CreatedOn = permission.CreatedOn,
            UpdatedOn = permission.UpdatedOn
        };

        return ApiResponse<MaterialIssuePermissionResponse>.Success(AppErrors.Success, response);
    }

    public async Task<ApiResponse<string>> UpdateAsync(int id, MaterialIssuePermissionRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                var permission = await _unitOfWork.Repository<MaterialIssuePermission>()
                    .Query(x => x.Id == id && !x.IsDeleted, false)
                    .Include(x => x.Items)
                        .ThenInclude(i => i.Batches)
                    .FirstOrDefaultAsync(cancellationToken);

                if (permission == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                if (!Enum.TryParse<MaterialIssueType>(request.Type, true, out var issueType))
                    return ApiResponse<string>.Failure(AppErrors.InvalidType);

                var (targetId, targetName, targetAccountId) = await ResolveTargetAsync(issueType, request.StoreId, request.TargetId, cancellationToken);
                if (targetId is null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                foreach (var oldItem in permission.Items)
                {
                    var item = await _unitOfWork.Repository<Item>().GetByIdAsync(oldItem.ItemId, cancellationToken);
                    if (item != null)
                    {
                        item.CurrentBalance += (long)oldItem.Quantity;
                        _unitOfWork.Repository<Item>().Update(item);
                    }

                    foreach (var batch in oldItem.Batches)
                    {
                        var itemBatch = await _unitOfWork.Repository<ItemBatch>().GetByIdAsync(batch.ItemBatchId, cancellationToken);
                        if (itemBatch != null)
                        {
                            itemBatch.RemainingQuantity += batch.Quantity;
                            _unitOfWork.Repository<ItemBatch>().Update(itemBatch);
                        }
                    }
                }

                _unitOfWork.Repository<MaterialIssueBatch>().RemoveRange(permission.Items.SelectMany(i => i.Batches));
                _unitOfWork.Repository<MaterialIssueItem>().RemoveRange(permission.Items);
                await _unitOfWork.CompleteAsync(cancellationToken);

                permission.Items = new List<MaterialIssueItem>();
                foreach (var reqItem in request.Items)
                {
                    var item = await _unitOfWork.Repository<Item>().GetByIdAsync(reqItem.ItemId, cancellationToken);
                    if (item == null)
                        return ApiResponse<string>.Failure(new ErrorModel($"الصنف رقم {reqItem.ItemId} غير موجود", AppStatusCode.NotFound));

                    if (reqItem.Quantity > item.CurrentBalance)
                        return ApiResponse<string>.Failure(new ErrorModel($"الكمية المطلوبة ({reqItem.Quantity}) للصنف '{item.Name}' أكبر من الرصيد الحالي ({item.CurrentBalance})", AppStatusCode.Failed));

                    decimal qtyToIssue = reqItem.Quantity;
                    decimal totalCost = 0m;

                    var batches = await _unitOfWork.Repository<ItemBatch>()
                        .Query(b => b.ItemId == item.Id && b.RemainingQuantity > 0)
                        .OrderBy(b => b.ExpiryDate ?? DateTime.MaxValue)
                        .ThenBy(b => b.Id)
                        .ToListAsync(cancellationToken);

                    var newItem = new MaterialIssueItem
                    {
                        ItemId = reqItem.ItemId,
                        Unit = reqItem.Unit,
                        Quantity = reqItem.Quantity,
                        Batches = new List<MaterialIssueBatch>()
                    };

                    foreach (var batch in batches)
                    {
                        if (qtyToIssue <= 0) break;

                        var takeQty = Math.Min(qtyToIssue, batch.RemainingQuantity);
                        batch.RemainingQuantity -= takeQty;
                        qtyToIssue -= takeQty;

                        totalCost += takeQty * batch.UnitCost;

                        var issueBatch = new MaterialIssueBatch
                        {
                            ItemBatchId = batch.Id,
                            Quantity = takeQty,
                            UnitCost = batch.UnitCost
                        };

                        newItem.Batches.Add(issueBatch);
                        _unitOfWork.Repository<ItemBatch>().Update(batch);
                    }

                    if (qtyToIssue > 0)
                        return ApiResponse<string>.Failure(new ErrorModel($"لا توجد كمية كافية للصنف '{item.Name}'", AppStatusCode.Failed));

                    newItem.UnitPrice = totalCost / newItem.Quantity;
                    newItem.TotalPrice = totalCost;
                    item.CurrentBalance -= (long)newItem.Quantity;
                    _unitOfWork.Repository<Item>().Update(item);

                    permission.Items.Add(newItem);
                }

                await _unitOfWork.CompleteAsync(cancellationToken);

                var restrictionRepo = _unitOfWork.Repository<DailyRestriction>();
                var restriction = await restrictionRepo.GetByIdAsync(permission.DailyRestrictionId ?? 0, cancellationToken);
                if (restriction != null)
                {
                    restriction.RestrictionDate = request.PermissionDate;
                    restriction.Description = $"تعديل إذن صرف مواد رقم {permission.PermissionNumber}";
                    restriction.Details = new List<DailyRestrictionDetail>
                {
                    new()
                    {
                        AccountId = targetAccountId,
                        Debit = permission.Items.Sum(i => i.TotalPrice),
                        Credit = 0,
                        From = permission.Store?.Name,
                        To = targetName
                    },
                    new()
                    {
                        AccountId = permission.Store.AccountId,
                        Debit = 0,
                        Credit = permission.Items.Sum(i => i.TotalPrice),
                        From = targetName,
                        To = permission.Store?.Name
                    }
                };
                    restrictionRepo.Update(restriction);
                }

                permission.Type = issueType;
                permission.TargetId = targetId;
                permission.PermissionDate = request.PermissionDate;
                permission.StoreId = request.StoreId;
                permission.Notes = request.Notes;
                permission.DisbursementRequestId = request.DisbursementRequestId;

                _unitOfWork.Repository<MaterialIssuePermission>().Update(permission);
                await _unitOfWork.CompleteAsync(cancellationToken);

                await _unitOfWork.CommitTransactionAsync(cancellationToken);
                return ApiResponse<string>.Success(AppErrors.UpdateSuccess, permission.Id.ToString());
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

    public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
            try
            {
                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                var permission = await _unitOfWork.Repository<MaterialIssuePermission>()
                    .Query(x => x.Id == id)
                    .Include(x => x.Items)
                        .ThenInclude(i => i.Batches)
                    .Include(x => x.Store)
                    .FirstOrDefaultAsync(cancellationToken);

                if (permission == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                var isDeleting = !permission.IsDeleted;
                permission.IsDeleted = isDeleting;

                foreach (var itemEntry in permission.Items)
                {
                    var item = await _unitOfWork.Repository<Item>().GetByIdAsync(itemEntry.ItemId, cancellationToken);
                    if (item == null) continue;

                    foreach (var issueBatch in itemEntry.Batches)
                    {
                        var batch = await _unitOfWork.Repository<ItemBatch>().GetByIdAsync(issueBatch.ItemBatchId, cancellationToken);
                        if (batch != null)
                        {
                            batch.RemainingQuantity += isDeleting ? issueBatch.Quantity : -issueBatch.Quantity;
                            _unitOfWork.Repository<ItemBatch>().Update(batch);
                        }
                    }

                    item.CurrentBalance += isDeleting ? (long)itemEntry.Quantity : -(long)itemEntry.Quantity;
                    _unitOfWork.Repository<Item>().Update(item);
                }

                if (permission.DailyRestrictionId.HasValue)
                {
                    var restriction = await _unitOfWork.Repository<DailyRestriction>().GetByIdAsync(permission.DailyRestrictionId.Value, cancellationToken);
                    if (restriction != null)
                    {
                        restriction.IsDeleted = isDeleting;
                        _unitOfWork.Repository<DailyRestriction>().Update(restriction);
                    }
                }

                _unitOfWork.Repository<MaterialIssuePermission>().Update(permission);
                await _unitOfWork.CompleteAsync(cancellationToken);

                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.Success);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
    }

    public async Task<ApiResponse<MaterialIssuePermissionToReturnResponse>> CreateForManufacturingAsync(MaterialIssuePermissionRequest request,int manufacturingOrderId, CancellationToken cancellationToken = default)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            if (!Enum.TryParse<MaterialIssueType>(request.Type, true, out var issueType))
                return ApiResponse<MaterialIssuePermissionToReturnResponse>
                    .Failure(AppErrors.InvalidType, new());

            var store = await _unitOfWork.Repository<Store>()
                .GetByIdAsync(request.StoreId, cancellationToken);

            if (store is null)
                return ApiResponse<MaterialIssuePermissionToReturnResponse>
                    .Failure(AppErrors.NotFound, new());

            var manufacturingOrder = await _unitOfWork.Repository<ManufacturingOrder>()
                .GetByIdAsync(manufacturingOrderId, cancellationToken);

            if (manufacturingOrder == null)
                return ApiResponse<MaterialIssuePermissionToReturnResponse>
                    .Failure(new ErrorModel("أمر التصنيع غير موجود", AppStatusCode.NotFound), new());

            foreach (var reqItem in request.Items)
            {
                var item = await _unitOfWork.Repository<Item>()
                    .GetByIdAsync(reqItem.ItemId, cancellationToken);

                if (item == null)
                    return ApiResponse<MaterialIssuePermissionToReturnResponse>
                        .Failure(new ErrorModel($"الصنف رقم {reqItem.ItemId} غير موجود", AppStatusCode.NotFound), new());

                var storeBalance = await GetItemBalanceInStore(item.Id, request.StoreId, cancellationToken);
                if (reqItem.Quantity > storeBalance)
                    return ApiResponse<MaterialIssuePermissionToReturnResponse>
                        .Failure(new ErrorModel(
                            $"الكمية المطلوبة ({reqItem.Quantity}) للصنف '{item.Name}' أكبر من الرصيد الحالي في المخزن ({storeBalance})",
                            AppStatusCode.Failed), new());
            }

            var permission = new MaterialIssuePermission
            {
                PermissionNumber = await GeneratePermissionNumber(cancellationToken),
                PermissionDate = request.PermissionDate,
                Notes = request.Notes,
                Type = issueType,
                TargetId = manufacturingOrderId,
                StoreId = request.StoreId,
                DocumentNumber = manufacturingOrderId.ToString(),
                Items = request.Items.Select(i => new MaterialIssueItem
                {
                    ItemId = i.ItemId,
                    Unit = i.Unit,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    TotalPrice = i.TotalPrice
                }).ToList(),
            };

            await _unitOfWork.Repository<MaterialIssuePermission>().AddAsync(permission, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            foreach (var issueItem in permission.Items)
            {
                var item = await _unitOfWork.Repository<Item>().GetByIdAsync(issueItem.ItemId, cancellationToken);

                decimal qtyToIssue = issueItem.Quantity;
                decimal totalIssueCost = 0m;

                var batches = await _unitOfWork.Repository<ItemBatch>()
                    .Query(b => b.ItemId == item.Id &&
                               b.StoreId == request.StoreId &&
                               b.RemainingQuantity > 0 &&
                               (b.IsDeleted == false))
                    .OrderBy(b => b.ExpiryDate ?? DateTime.MaxValue)
                    .ThenBy(b => b.Id)
                    .ToListAsync(cancellationToken);

                foreach (var batch in batches)
                {
                    if (qtyToIssue <= 0) break;

                    var takeQty = Math.Min(qtyToIssue, batch.RemainingQuantity);

                    batch.RemainingQuantity -= takeQty;
                    qtyToIssue -= takeQty;

                    totalIssueCost += takeQty * batch.UnitCost;

                    await _unitOfWork.Repository<MaterialIssueBatch>().AddAsync(new MaterialIssueBatch
                    {
                        MaterialIssueItemId = issueItem.Id,
                        ItemBatchId = batch.Id,
                        BatchNumber = batch.BatchNumber,
                        Quantity = takeQty,
                        UnitCost = batch.UnitCost
                    }, cancellationToken);

                    _unitOfWork.Repository<ItemBatch>().Update(batch);
                }

                if (qtyToIssue > 0)
                {
                    await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                    return ApiResponse<MaterialIssuePermissionToReturnResponse>
                        .Failure(new ErrorModel($"لا توجد كمية كافية للصنف '{item.Name}' في المخزن المحدد", AppStatusCode.Failed), new());
                }

                issueItem.UnitPrice = totalIssueCost / issueItem.Quantity;
                issueItem.TotalPrice = totalIssueCost;

                item.CurrentBalance -= (long)issueItem.Quantity;
                _unitOfWork.Repository<Item>().Update(item);

                await _inventoryMonitoringService.CheckItemStockAsync(item.Id, cancellationToken);
            }

            await _unitOfWork.CompleteAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return ApiResponse<MaterialIssuePermissionToReturnResponse>
                .Success(AppErrors.AddSuccess, new MaterialIssuePermissionToReturnResponse
                {
                    Id = permission.Id,
                    Number = permission.PermissionNumber,
                    StoreName = store.Name,
                    TargetName = $"أمر تصنيع {manufacturingOrder.OrderNumber}"
                });
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            _logger.LogError(ex, "Error in CreateForManufacturingAsync");
            return ApiResponse<MaterialIssuePermissionToReturnResponse>
                .Failure(AppErrors.TransactionFailed, new());
        }
    }

    private async Task<decimal> GetItemBalanceInStore(int itemId, int storeId, CancellationToken cancellationToken)
    {
        var batches = await _unitOfWork.Repository<ItemBatch>()
            .Query(b => b.ItemId == itemId &&
                       b.StoreId == storeId &&
                       b.RemainingQuantity > 0 &&
                       (b.IsDeleted == false))
            .ToListAsync(cancellationToken);

        return batches.Sum(b => b.RemainingQuantity);
    }


    private async Task<string> GeneratePermissionNumber(CancellationToken cancellationToken)
    {
        var year = DateTime.Now.Year;
        var count = await _unitOfWork.Repository<MaterialIssuePermission>()
            .CountAsync(x => x.PermissionDate.HasValue && x.PermissionDate.Value.Year == year, cancellationToken);
        return $"MI-{year}-{(count + 1):D5}";
    }

    private async Task<(int? TargetId, string TargetName, int? accountId)> ResolveTargetAsync(MaterialIssueType type, int storeId, int? targetId, CancellationToken cancellationToken)
    {
        var settingsResult = await _settingsService.GetAsync(cancellationToken);

        var inventoryLossAccountId = settingsResult.Result?.InventoryLossAccountId;
        if (inventoryLossAccountId == null)
        {
            throw new Exception("حساب خسائر فرق الجرد غير معرف في الإعدادات");
        }
        switch (type)
        {
            case MaterialIssueType.Sales:
                var customer = await _unitOfWork.Repository<Customer>().GetByIdAsync(targetId ?? 0, cancellationToken);
                return customer is not null ? (customer.Id, customer.Name, customer.AccountId) : (null, string.Empty, null);

            case MaterialIssueType.Return:
                var supplier = await _unitOfWork.Repository<Supplier>().GetByIdAsync(targetId ?? 0, cancellationToken);
                return supplier is not null ? (supplier.Id, supplier.Name, supplier.AccountId) : (null, string.Empty, null);

            case MaterialIssueType.Transfer:
                var targetStore = await _unitOfWork.Repository<Store>().GetByIdAsync(targetId ?? 0, cancellationToken);
                return targetStore is not null ? (targetStore.Id, targetStore.Name, targetStore.AccountId) : (null, string.Empty, null);

            case MaterialIssueType.Department:
                var department = await _unitOfWork.Repository<JobDepartment>().GetByIdAsync(targetId ?? 0, cancellationToken);
                return department is not null ? (department.Id, department.Name, department.AccountId) : (null, string.Empty, null);

            case MaterialIssueType.Waste:
                var store = await _unitOfWork.Repository<Store>().GetByIdAsync(storeId, cancellationToken);
                return store is not null ? (store.Id, store.Name, store.AccountId) : (null, string.Empty, null);

            case MaterialIssueType.ShortageFromStockCount:
                {
                    var storeS = await _unitOfWork.Repository<Store>().GetByIdAsync(storeId, cancellationToken);

                    if (storeS == null)
                        throw new Exception("المخزن غير موجود");

                    return (storeS.Id, "عجز جرد مخزن", inventoryLossAccountId
                    );
                }

            case MaterialIssueType.Manufacturing:
                var manufacturingOrder = await _unitOfWork.Repository<ManufacturingOrder>()
                    .GetByIdAsync(targetId ?? 0, cancellationToken);
                if (manufacturingOrder is not null)
                {
                    var product = await _unitOfWork.Repository<Product>()
                        .GetByIdAsync(manufacturingOrder.ProductId, cancellationToken);
                    return (manufacturingOrder.Id, $"أمر تصنيع #{manufacturingOrder.OrderNumber} - {product?.ProductName}", null);
                }
                return (null, string.Empty, null);

            default:
                return (null, "N/A", null);
        }
    }


    public async Task<ApiResponse<MaterialIssuePermission>> CreateMaterialIssuePermissionWithoutRestrictionAsync(MaterialIssuePermissionRequest request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<MaterialIssueType>(request.Type, true, out var issueType))
            throw new Exception("نوع إذن الصرف غير صحيح");

        var store = await _unitOfWork.Repository<Store>()
            .GetByIdAsync(request.StoreId, cancellationToken);
        if (store == null)
            throw new Exception("المخزن غير موجود");

        var (targetId, targetName, targetAccountId) =
            await ResolveTargetAsync(issueType, request.StoreId, request.TargetId, cancellationToken);

        if (issueType != MaterialIssueType.Waste && !targetAccountId.HasValue)
            throw new Exception("الحساب المحاسبي للجهة المستهدفة غير موجود");

        foreach (var reqItem in request.Items)
        {
            var item = await _unitOfWork.Repository<Item>()
                .GetByIdAsync(reqItem.ItemId, cancellationToken);
            if (item == null)
                throw new Exception($"الصنف رقم {reqItem.ItemId} غير موجود");

            if (reqItem.Quantity > item.CurrentBalance)
                throw new Exception($"الكمية المطلوبة ({reqItem.Quantity}) للصنف '{item.Name}' أكبر من الرصيد الحالي ({item.CurrentBalance})");
        }

        var permission = new MaterialIssuePermission
        {
            PermissionNumber = await GeneratePermissionNumber(cancellationToken),
            PermissionDate = request.PermissionDate ?? DateTime.UtcNow,
            Notes = request.Notes,
            StoreId = request.StoreId,
            Type = issueType,
            TargetId = targetId,
            DisbursementRequestId = request.DisbursementRequestId,
            IsAutoIssue = true,
            DailyRestrictionId = null
        };

        await _unitOfWork.Repository<MaterialIssuePermission>().AddAsync(permission, cancellationToken);
        await _unitOfWork.CompleteAsync(cancellationToken);

        foreach (var reqItem in request.Items)
        {
            var item = await _unitOfWork.Repository<Item>()
                .GetByIdAsync(reqItem.ItemId, cancellationToken);

            decimal qtyToIssue = reqItem.Quantity;
            decimal totalIssueCost = 0m;

            var issueItem = new MaterialIssueItem
            {
                MaterialIssuePermissionId = permission.Id,
                ItemId = reqItem.ItemId,
                Quantity = reqItem.Quantity,
                Unit = reqItem.Unit
            };

            await _unitOfWork.Repository<MaterialIssueItem>()
                .AddAsync(issueItem, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            var batches = await _unitOfWork.Repository<ItemBatch>()
                .Query(b =>
                    b.ItemId == item!.Id &&
                    b.StoreId == request.StoreId &&
                    b.RemainingQuantity > 0)
                .OrderBy(b => b.ExpiryDate ?? DateTime.MaxValue)
                .ThenBy(b => b.Id)
                .ToListAsync(cancellationToken);

            foreach (var batch in batches)
            {
                if (qtyToIssue <= 0) break;

                var takeQty = Math.Min(qtyToIssue, batch.RemainingQuantity);
                batch.RemainingQuantity -= takeQty;
                qtyToIssue -= takeQty;
                totalIssueCost += takeQty * batch.UnitCost;

                await _unitOfWork.Repository<MaterialIssueBatch>()
                    .AddAsync(new MaterialIssueBatch
                    {
                        MaterialIssueItemId = issueItem.Id,
                        ItemBatchId = batch.Id,
                        BatchNumber = batch.BatchNumber,
                        Quantity = takeQty,
                        UnitCost = batch.UnitCost
                    }, cancellationToken);

                _unitOfWork.Repository<ItemBatch>().Update(batch);
            }

            if (qtyToIssue > 0)
                throw new Exception($"لا توجد كمية كافية للصنف '{item!.Name}'");

            issueItem.UnitPrice = totalIssueCost / issueItem.Quantity;
            issueItem.TotalPrice = totalIssueCost;

            item!.CurrentBalance -= (long)issueItem.Quantity;
            _unitOfWork.Repository<Item>().Update(item);
        }

        await _unitOfWork.CompleteAsync(cancellationToken);
        return ApiResponse<MaterialIssuePermission>.Success(AppErrors.AddSuccess, permission);

    }

}
