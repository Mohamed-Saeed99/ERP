using mogaERP.Domain.Contracts.AccountingModule.DailyRestriction;
using mogaERP.Domain.Contracts.InventoryModule.InventoryCount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Interfaces.InventoryModule
{
    public interface IInventoryCountService
    {
        Task<ApiResponse<PartialDailyRestrictionResponse>> ExecuteStockCountAsync(InventoryStockCountRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<List<StockSheetItemResponse>>> GetStockSheetAsync(int storeId, CancellationToken cancellationToken = default);
        Task<ApiResponse<InventoryCountDetailsResponse>> GetStockCountByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ApiResponse<List<InventoryCountResponse>>> GetAllStockCountsAsync(CancellationToken cancellationToken = default);
    }
}
