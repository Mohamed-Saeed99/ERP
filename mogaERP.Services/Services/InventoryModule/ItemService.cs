using Mapster;
using Microsoft.Extensions.Logging;
using mogaERP.Domain.Contracts.InventoryModule.Items;
using mogaERP.Domain.Interfaces.InventoryModule;
using mogaERP.Domain.Interfaces.SettingsModule;

namespace mogaERP.Services.Services.InventoryModule;
public class ItemService(
    IUnitOfWork unitOfWork,
    ISettingsService settingsService,
    IMapper mapper, ILogger<ItemService> logger
    ) : IItemService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IMapper _mapper = mapper;
    private readonly ILogger<ItemService> _logger = logger;
    private readonly ISettingsService _settingsService = settingsService;

    public async Task<ApiResponse<string>> CreateItemAsync(ItemRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var unitExists = await _unitOfWork.Repository<ItemUnit>()
                             .AnyAsync(u => u.Id == request.UnitId, cancellationToken);

            if (!unitExists)
                return ApiResponse<string>.Failure(new ErrorModel("Unit not Found", AppStatusCode.NotFound));

            var groupExists = await _unitOfWork.Repository<ItemGroup>()
                             .AnyAsync(g => g.Id == request.GroupId, cancellationToken);

            if (!groupExists)
                return ApiResponse<string>.Failure(new ErrorModel("Group not Found", AppStatusCode.NotFound));

            var item = request.Adapt<Item>();

            // item.CurrentBalance = request.OpeningBalance;

            await _unitOfWork.Repository<Item>().AddAsync(item, cancellationToken);

            await _unitOfWork.CompleteAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.AddSuccess, item.Id.ToString());

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating item");
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<string>> DeleteItemAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var item = await _unitOfWork.Repository<Item>().GetByIdAsync(id, cancellationToken);
            if (item == null)
                return ApiResponse<string>.Failure(AppErrors.NotFound);

           
            var isUsedInReceipt = await _unitOfWork.Repository<ReceiptPermissionItem>()
                .AnyAsync(x => x.ItemId == id, cancellationToken);

           
            var isUsedInMaterialIssue = await _unitOfWork.Repository<MaterialIssueItem>()
                .AnyAsync(x => x.ItemId == id, cancellationToken);

            if (isUsedInReceipt || isUsedInMaterialIssue)
            {
                return ApiResponse<string>.Failure(
                    new ErrorModel("لا يمكن حذف هذا الصنف لأنه مستخدم في إذونات استلام أو صرف", AppErrors.TransactionFailed.Status)
                );
            }

           
            item.IsDeleted = !item.IsDeleted;

            _unitOfWork.Repository<Item>().Update(item);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return ApiResponse<string>.Success(new ErrorModel(AppErrors.DeleteSuccess.Message, AppErrors.DeleteSuccess.Status));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while deleting item with id {ItemId}", id);
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<PagedResponse<ItemResponse>>> GetAllItemsAsync(SearchRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var spec = new ItemSpecification(request);

            var items = await _unitOfWork.Repository<Item>().ListAsync(spec, cancellationToken);

            var countSpec = new ItemSpecification(request);

            countSpec.DisablePagination(); // To get the total count without pagination

            var totalCount = await _unitOfWork.Repository<Item>().CountBySpecAsync(countSpec, cancellationToken);

            var itemResponses = _mapper.Map<IReadOnlyList<ItemResponse>>(items);

            var paged = new PagedResponse<ItemResponse>(itemResponses, totalCount, request.PageNumber, request.PageSize);

            return ApiResponse<PagedResponse<ItemResponse>>.Success(AppErrors.Success, paged);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while retrieving all items");
            return ApiResponse<PagedResponse<ItemResponse>>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<ItemResponse>> GetItemByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var spec = new ItemSpecification(id);

            var item = await _unitOfWork.Repository<Item>().GetEntityWithSpecAsync(spec, cancellationToken);

            if (item == null)
                return ApiResponse<ItemResponse>.Failure(AppErrors.NotFound);

            var itemResponse = _mapper.Map<ItemResponse>(item);

            return ApiResponse<ItemResponse>.Success(AppErrors.Success, itemResponse);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while retrieving item with id {ItemId}", id);
            return ApiResponse<ItemResponse>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<string>> UpdateItemAsync(int id, ItemRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var item = await _unitOfWork.Repository<Item>().GetByIdAsync(id, cancellationToken);

            if (item == null)
                return ApiResponse<string>.Failure(AppErrors.NotFound);

            var unitExists = await _unitOfWork.Repository<ItemUnit>()
                             .AnyAsync(u => u.Id == request.UnitId, cancellationToken);
            if (!unitExists)
                return ApiResponse<string>.Failure(new ErrorModel("Unit not Found", AppStatusCode.NotFound));
            var groupExists = await _unitOfWork.Repository<ItemGroup>()
                             .AnyAsync(g => g.Id == request.GroupId, cancellationToken);
            if (!groupExists)
                return ApiResponse<string>.Failure(new ErrorModel("Group not Found", AppStatusCode.NotFound));

            item = request.Adapt(item);

            _unitOfWork.Repository<Item>().Update(item);
            await _unitOfWork.CompleteAsync(cancellationToken);
            return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating item with id {ItemId}", id);
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<string>> AddItemOpeningBalance(int id, ItemOpeningBalanceRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var item = await _unitOfWork.Repository<Item>().GetByIdAsync(id, cancellationToken);

            if (item == null)
                return ApiResponse<string>.Failure(AppErrors.NotFound);

            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            var oldQty = (decimal)item.CurrentBalance;
            var oldAvgCost = item.AverageCost;

            var newQty = request.OpeningBalance;
            var newPrice = item.Price;

            decimal totalQty = oldQty + newQty;

            decimal weightedCost =
                totalQty == 0
                ? newPrice
                : (oldQty * oldAvgCost + newQty * newPrice) / totalQty;

            item.CurrentBalance = (long)totalQty;
            item.OpeningBalance = newQty;
            item.AverageCost = weightedCost;

            var newAvgCost = new ItemAverageCost
            {
                ItemId = item.Id,
                AverageCost = weightedCost,
                AverageDate = DateTime.Now
            };

            await _unitOfWork.Repository<ItemAverageCost>().AddAsync(newAvgCost, cancellationToken);

            var existingBatchesCount = await _unitOfWork.Repository<ItemBatch>()
                .Query(x => x.ItemId == item.Id && x.IsOpeningBalance)
                .CountAsync(cancellationToken);

            var seq = (existingBatchesCount + 1).ToString("D3");
            var mmYY = (request.ProductionDate ?? DateTime.Now).ToString("MMyy");
            var expYY = (request.ExpiryDate?.Year ?? DateTime.Now.Year)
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

            var settingsResult = await _settingsService.GetAsync(cancellationToken);

            var mainStoreId = settingsResult.Result.MainStoreId;

            if (mainStoreId == null)
            {
                throw new Exception("حساب المخزن الرئيسي غير معرف في الإعدادات");
            }
            var batch = new ItemBatch
            {
                ItemId = item.Id,
                StoreId = mainStoreId,
                Quantity = newQty,
                RemainingQuantity = newQty,
                UnitCost = newPrice,
                ProductionDate = request.ProductionDate,
                ExpiryDate = request.ExpiryDate,
                IsOpeningBalance = true,
                BatchNumber = batchNumber,
                IsDeleted = false
            };

            await _unitOfWork.Repository<ItemBatch>().AddAsync(batch, cancellationToken);

            _unitOfWork.Repository<Item>().Update(item);

            await _unitOfWork.CompleteAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.Success);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while adding opening balance for item with id {ItemId}", id);
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }
}
