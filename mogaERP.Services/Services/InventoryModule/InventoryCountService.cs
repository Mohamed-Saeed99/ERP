using mogaERP.Domain.Contracts.AccountingModule.DailyRestriction;
using mogaERP.Domain.Contracts.InventoryModule.InventoryCount;
using mogaERP.Domain.Contracts.InventoryModule.MaterialIssues;
using mogaERP.Domain.Contracts.InventoryModule.ReceiptPermissions;
using mogaERP.Domain.Interfaces.AccountingModule;
using mogaERP.Domain.Interfaces.InventoryModule;
using mogaERP.Domain.Interfaces.SettingsModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Services.Services.InventoryModule
{

    public class InventoryCountService : IInventoryCountService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDailyRestrictionService _dailyRestrictionService;
        private readonly IReceiptPermissionService _receiptPermissionService;
        private readonly IMaterialIssuePermissionService _issueVoucherService;
        private readonly ISettingsService _settingsService;
        public InventoryCountService(IUnitOfWork unitOfWork, IDailyRestrictionService dailyRestrictionService, IReceiptPermissionService receiptPermissionService, IMaterialIssuePermissionService issueVoucherService, ISettingsService settingsService)
        {
            _unitOfWork = unitOfWork;
            _dailyRestrictionService = dailyRestrictionService;
            _receiptPermissionService = receiptPermissionService;
            _issueVoucherService = issueVoucherService;
            _settingsService = settingsService;
        }

        public async Task<ApiResponse<List<StockSheetItemResponse>>> GetStockSheetAsync(int storeId, CancellationToken cancellationToken = default)
        {
            var items = await _unitOfWork.Repository<ItemBatch>()
                .Query(b => b.StoreId == storeId)
                .GroupBy(b => new { b.ItemId, b.Item.Name })
                .Select(g => new StockSheetItemResponse
                {
                    ItemId = g.Key.ItemId,
                    ItemName = g.Key.Name,
                    SystemQuantity = g.Sum(x => x.RemainingQuantity)
                })
                .OrderBy(x => x.ItemName)
                .ToListAsync(cancellationToken);

            return ApiResponse<List<StockSheetItemResponse>>
                .Success(AppErrors.Success, items);
        }
        public async Task<ApiResponse<List<InventoryCountResponse>>> GetAllStockCountsAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var countsData = await _unitOfWork.Repository<InventoryCount>()
                    .Query()
                    .Include(c => c.Store)
                    .Include(c => c.CreatedBy)
                    .Include(c => c.Items)
                        .ThenInclude(i => i.Item)
                    .OrderByDescending(c => c.CountDate)
                    .Select(c => new
                    {
                        c.Id,
                        c.CountDate,
                        c.Notes,
                        c.Status,
                        StoreName = c.Store.Name,
                        CreatedById = c.CreatedById,
                        CreatedByUser = c.CreatedBy != null ? c.CreatedBy.Name : null,
                        Items = c.Items.Select(i => new
                        {
                            i.SystemQuantity,
                            i.ActualQuantity,
                            ItemCost = i.Item.AverageCost,
                            ItemName = i.Item.Name
                        }).ToList()
                    })
                    .ToListAsync(cancellationToken);

                var response = countsData.Select(c =>
                {
                    decimal shortageQuantity = 0;
                    decimal surplusQuantity = 0;
                    decimal shortageValue = 0;
                    decimal surplusValue = 0;
                    int itemsWithIssues = 0;
                    int totalItems = c.Items.Count;

                    foreach (var item in c.Items)
                    {
                        decimal diff = item.ActualQuantity - item.SystemQuantity;

                        if (diff < 0)
                        {
                            var absDiff = Math.Abs(diff);
                            shortageQuantity += absDiff;
                            shortageValue += absDiff * item.ItemCost;
                            itemsWithIssues++;
                        }
                        else if (diff > 0)
                        {
                            surplusQuantity += diff;
                            surplusValue += diff * item.ItemCost;
                            itemsWithIssues++;
                        }
                    }

                    return new InventoryCountResponse
                    {
                        Id = c.Id,
                        Date = c.CountDate,
                        Description = c.Notes,
                        StoreName = c.StoreName,
                        Status = c.Status.ToString(),
                        PerformedBy = !string.IsNullOrEmpty(c.CreatedByUser) ? c.CreatedByUser : (!string.IsNullOrEmpty(c.CreatedById) ? c.CreatedById : "غير معروف"),
                        ShortageQuantity = shortageQuantity,
                        SurplusQuantity = surplusQuantity,
                        ShortageValue = shortageValue,
                        SurplusValue = surplusValue,
                        HasIssues = shortageQuantity > 0 || surplusQuantity > 0,
                        StatusLabel = (shortageQuantity > 0 || surplusQuantity > 0) ? "غير سليم" : "سليم"
                    };
                }).ToList();

                return ApiResponse<List<InventoryCountResponse>>
                    .Success(AppErrors.Success, response);
            }
            catch (Exception ex)
            {
                return ApiResponse<List<InventoryCountResponse>>.Failure(AppErrors.NotFound);
            }
        }

        public async Task<ApiResponse<InventoryCountDetailsResponse>> GetStockCountByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var count = await _unitOfWork.Repository<InventoryCount>()
                .Query(c => c.Id == id)
                .Include(c => c.Store)
                .Include(c => c.Items)
                    .ThenInclude(i => i.Item)
                .FirstOrDefaultAsync(cancellationToken);

            if (count == null)
                return ApiResponse<InventoryCountDetailsResponse>.Failure(AppErrors.NotFound);

            var response = new InventoryCountDetailsResponse
            {
                Id = count.Id,
                Date = count.CountDate,
                Notes = count.Notes,
                StoreName = count.Store.Name,
                Status = count.Status.ToString()
            };

            foreach (var item in count.Items)
            {
                var diff = item.Difference;

                response.Items.Add(new InventoryCountItemResponse
                {
                    ItemId = item.ItemId,
                    ItemName = item.Item.Name,

                    SystemQuantity = item.SystemQuantity,
                    ActualQuantity = item.ActualQuantity,
                    Difference = diff,

                    HasIssue = diff != 0,
                    StatusLabel = diff == 0
                        ? "سليم"
                        : diff > 0
                            ? "زيادة"
                            : "عجز"
                });

                if (diff > 0)
                    response.TotalSurplus += diff;

                if (diff < 0)
                    response.TotalShortage += Math.Abs(diff);
            }

            return ApiResponse<InventoryCountDetailsResponse>.Success(AppErrors.Success, response);
        }


        public async Task<ApiResponse<PartialDailyRestrictionResponse>> ExecuteStockCountAsync(InventoryStockCountRequest request, CancellationToken cancellationToken = default)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var storeRepo = _unitOfWork.Repository<Store>();
                var itemRepo = _unitOfWork.Repository<Item>();
                var batchRepo = _unitOfWork.Repository<ItemBatch>();
                var countRepo = _unitOfWork.Repository<InventoryCount>();
                var countItemRepo = _unitOfWork.Repository<InventoryCountItem>();

                var store = await storeRepo.GetByIdAsync(request.StoreId, cancellationToken);
                if (store == null)
                {
                    return ApiResponse<PartialDailyRestrictionResponse>.Failure(
                        new ErrorModel("المخزن غير موجود", AppStatusCode.NotFound));
                }

                var systemQtyMap = await batchRepo
                    .Query(b => b.StoreId == store.Id)
                    .GroupBy(b => b.ItemId)
                    .Select(g => new
                    {
                        ItemId = g.Key,
                        Qty = g.Sum(x => x.RemainingQuantity)
                    })
                    .ToDictionaryAsync(x => x.ItemId, x => x.Qty, cancellationToken);

                var countHeader = new InventoryCount
                {
                    StoreId = store.Id,
                    Notes = request.Notes,
                    Status = InventoryCountStatus.Draft,
                    CountDate = DateTime.UtcNow
                };

                await countRepo.AddAsync(countHeader, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                foreach (var line in request.Items)
                {
                    var item = await itemRepo
                        .Query(i => i.Id == line.ItemId)
                        .Include(i => i.Unit)
                        .AsNoTracking()
                        .FirstOrDefaultAsync(cancellationToken);

                    if (item == null)
                        throw new Exception($"الصنف رقم {line.ItemId} غير موجود");

                    if (item.Unit == null)
                        throw new Exception($"وحدة الصنف غير معرفة للصنف {item.Name}");

                    var countLine = new InventoryCountItem
                    {
                        InventoryCountId = countHeader.Id,
                        ItemId = line.ItemId,
                        SystemQuantity = systemQtyMap.GetValueOrDefault(line.ItemId),
                        ActualQuantity = line.ActualQuantity
                    };

                    await countItemRepo.AddAsync(countLine, cancellationToken);
                    countHeader.Items.Add(countLine);
                }

                await _unitOfWork.CompleteAsync(cancellationToken);

                var savedLines = await countItemRepo
                    .Query(l => l.InventoryCountId == countHeader.Id)
                    .Include(l => l.Item)
                        .ThenInclude(i => i.Unit)
                    .ToListAsync(cancellationToken);

                var errors = new List<string>();

                foreach (var invLine in savedLines)
                {
                    var diff = invLine.Difference;
                    if (diff == 0) continue;

                    var itemEntity = await itemRepo
                        .Query(i => i.Id == invLine.ItemId)
                        .Include(i => i.Unit)
                        .AsNoTracking()
                        .FirstOrDefaultAsync(cancellationToken);

                    if (itemEntity == null)
                    {
                        errors.Add($"الصنف {invLine.ItemId} غير موجود");
                        continue;
                    }

                    try
                    {
                        if (diff > 0)
                        {
                            var increaseResult = await HandleStockCountIncreaseAsync(
                                store, itemEntity, diff, countHeader, cancellationToken);

                            if (!increaseResult.IsSuccess)
                            {
                                errors.Add($"خطأ في معالجة زيادة الصنف {itemEntity.Name}: {increaseResult.Message}");
                            }
                        }
                        else
                        {
                            var decreaseResult = await HandleStockCountDecreaseAsync(
                                store, itemEntity, Math.Abs(diff), countHeader, cancellationToken);

                            if (!decreaseResult.IsSuccess)
                            {
                                errors.Add($"خطأ في معالجة عجز الصنف {itemEntity.Name}: {decreaseResult.Message}");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        errors.Add($"خطأ غير متوقع في الصنف {itemEntity.Name}: {ex.Message}");
                    }
                }

                if (errors.Any())
                {
                    await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                    return ApiResponse<PartialDailyRestrictionResponse>.Failure(
                        new ErrorModel(string.Join("; ", errors), AppStatusCode.Failed));
                }

                countHeader.Status = InventoryCountStatus.Approved;
                countRepo.Update(countHeader);

                await _unitOfWork.CompleteAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return ApiResponse<PartialDailyRestrictionResponse>.Success(
                    AppErrors.Success,
                    new PartialDailyRestrictionResponse
                    {
                        Id = countHeader.Id,
                        Amount = 0,
                        From = "تسوية جرد",
                        To = store.Name,
                        RestrictionNumber = "—",
                        AccountingGuidanceName = "أذون الجرد"
                    });
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return ApiResponse<PartialDailyRestrictionResponse>.Failure(AppErrors.TransactionFailed);
            }
        }

        private async Task<ApiResponse<DailyRestriction>> HandleStockCountIncreaseAsync(Store store, Item item, decimal difference, InventoryCount inventoryCount, CancellationToken cancellationToken)
        {
            try
            {
                var receiptDto = new ReceiptPermissionRequest
                {
                    DocumentNumber = await GenerateStockCountDocumentNumberAsync(cancellationToken),
                    PermissionDate = DateTime.UtcNow,
                    StoreId = store.Id,
                    Notes = $"تسوية زيادة جرد للصنف {item.Name}",
                    ReceiptType = ReceiptType.SurplusFromStockCount,
                    Items = new List<ReceiptPermissionItemRequest>
                    {
                        new()
                        {
                            ItemId = item.Id,
                            Unit = item.Unit!.Name,
                            Quantity = difference,
                            UnitPrice = item.AverageCost,
                            TotalPrice = difference * item.AverageCost
                        }
                    }
                };

                var receiptResponse = await _receiptPermissionService.CreateReceiptPermissionWithoutRestrictionAsync(receiptDto, cancellationToken);

                if (!receiptResponse.IsSuccess)
                {
                    return ApiResponse<DailyRestriction>.Failure(AppErrors.TransactionFailed);
                }

                var receiptPermission = receiptResponse.Result;

                var increaseAmount = difference * item.AverageCost;

                var settingsResult = await _settingsService.GetAsync(cancellationToken);

                var inventoryGainAccountId = settingsResult.Result?.InventoryGainAccountId;

                if (inventoryGainAccountId == null)
                {
                    throw new Exception("حساب أرباح فرق الجرد غير معرف في الإعدادات");
                }
                var increaseRestriction = new DailyRestriction
                {
                    RestrictionNumber = await _dailyRestrictionService.GenerateRestrictionNumberAsync(cancellationToken),
                    RestrictionDate = DateTime.UtcNow,
                    AccountingGuidance = AccountingGuidances.Stores,
                    RestrictionType = RestrictionTypes.DoubleEntry,
                    Description = $"قيد تسوية زيادة جرد – إذن {receiptPermission.PermissionNumber}",
                    Details = new List<DailyRestrictionDetail>
                    {
                        new()
                        {
                            AccountId = store.AccountId,
                            Debit = increaseAmount,
                            Credit = 0,
                            Note = $"استلام زيادة جرد للصنف {item.Name}"
                        },
                        new()
                        {
                            AccountId = inventoryGainAccountId,
                            Debit = 0,
                            Credit = increaseAmount,
                            Note = $"أرباح فروق الجرد للصنف {item.Name}"
                        }
                    }
                };

                await _unitOfWork.Repository<DailyRestriction>()
                    .AddAsync(increaseRestriction, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                receiptPermission.DailyRestrictionId = increaseRestriction.Id;
                _unitOfWork.Repository<ReceiptPermission>().Update(receiptPermission);

                inventoryCount.DailyRestrictionId = increaseRestriction.Id;
                _unitOfWork.Repository<InventoryCount>().Update(inventoryCount);

                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<DailyRestriction>.Success(AppErrors.Success, increaseRestriction);
            }
            catch (Exception ex)
            {
                return ApiResponse<DailyRestriction>.Failure(
                    new ErrorModel($"خطأ في معالجة الزيادة: {ex.Message}", AppStatusCode.Failed));
            }
        }


        private async Task<ApiResponse<DailyRestriction>> HandleStockCountDecreaseAsync(Store store, Item item, decimal shortageQty, InventoryCount inventoryCount, CancellationToken cancellationToken)
        {
            try
            {
                var availableQty = await _unitOfWork.Repository<ItemBatch>()
                    .Query(b => b.ItemId == item.Id &&
                                b.StoreId == store.Id &&
                                b.RemainingQuantity > 0)
                    .SumAsync(b => b.RemainingQuantity, cancellationToken);

                if (availableQty < shortageQty)
                {
                    return ApiResponse<DailyRestriction>.Failure(
                        new ErrorModel($"الكمية المتاحة ({availableQty}) أقل من العجز المطلوب ({shortageQty}) للصنف {item.Name}",
                        AppStatusCode.Failed));
                }

                var issueRequest = new MaterialIssuePermissionRequest
                {
                    Type = MaterialIssueType.ShortageFromStockCount.ToString(),
                    StoreId = store.Id,
                    PermissionDate = DateTime.UtcNow,
                    Notes = $"تسوية عجز جرد للصنف {item.Name}",
                    Items = new List<MaterialIssueItemRequest>
                    {
                        new()
                        {
                            ItemId = item.Id,
                            Quantity = shortageQty,
                            Unit = item.Unit!.Name
                        }
                    }
                };

                var issueResponse = await _issueVoucherService.CreateMaterialIssuePermissionWithoutRestrictionAsync(
                    issueRequest, cancellationToken);

                if (!issueResponse.IsSuccess)
                {
                    return ApiResponse<DailyRestriction>.Failure(
                        new ErrorModel($"فشل إنشاء إذن صرف: {issueResponse.Message}",
                        AppStatusCode.Failed));
                }

                var issuePermission = issueResponse.Result;

                var shortageAmount = shortageQty * item.AverageCost;

                var settingsResult = await _settingsService.GetAsync(cancellationToken);

                var inventoryLossAccountId = settingsResult.Result?.InventoryLossAccountId;

                if (inventoryLossAccountId == null)
                {
                    throw new Exception("حساب خسائر فرق الجرد غير معرف في الإعدادات");
                }
                var shortageRestriction = new DailyRestriction
                {
                    RestrictionNumber = await _dailyRestrictionService.GenerateRestrictionNumberAsync(cancellationToken),
                    RestrictionDate = DateTime.UtcNow,
                    AccountingGuidance = AccountingGuidances.Stores,
                    RestrictionType = RestrictionTypes.DoubleEntry,
                    Description = $"قيد تسوية عجز جرد – إذن {issuePermission.PermissionNumber}",
                    Details = new List<DailyRestrictionDetail>
                    {
                        new()
                        {
                            AccountId = inventoryLossAccountId,
                            Debit = shortageAmount,
                            Credit = 0,
                            Note = $"عجز جرد للصنف {item.Name}"
                        },
                        new()
                        {
                            AccountId = store.AccountId,
                            Debit = 0,
                            Credit = shortageAmount,
                            Note = $"تحميل العجز على المخزن"
                        }
                    }
                };

                await _unitOfWork.Repository<DailyRestriction>().AddAsync(shortageRestriction, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                issuePermission.DailyRestrictionId = shortageRestriction.Id;
                _unitOfWork.Repository<MaterialIssuePermission>().Update(issuePermission);

                inventoryCount.DailyRestrictionId = shortageRestriction.Id;
                _unitOfWork.Repository<InventoryCount>().Update(inventoryCount);

                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<DailyRestriction>.Success(AppErrors.Success, shortageRestriction);
            }
            catch (Exception ex)
            {
                return ApiResponse<DailyRestriction>.Failure(
                    new ErrorModel($"خطأ في معالجة العجز: {ex.Message}", AppStatusCode.Failed));
            }
        }

        private async Task<string> GenerateStockCountDocumentNumberAsync(CancellationToken ct)
        {
            var repo = _unitOfWork.Repository<ReceiptPermission>();
            var year = DateTime.Now.Year;
            var existingCount = await repo.Query(x =>
                    x.PermissionDate!.Value.Date == DateTime.UtcNow.Date &&
                    x.Type == ReceiptType.SurplusFromStockCount).CountAsync(ct);

            return $"SC-{year}-{(existingCount + 1):D5}";

        }
    }
}
