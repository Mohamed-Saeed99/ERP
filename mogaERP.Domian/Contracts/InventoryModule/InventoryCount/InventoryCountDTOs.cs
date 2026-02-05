using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Contracts.InventoryModule.InventoryCount
{
    public class InventoryStockCountRequest
    {
        public int StoreId { get; set; }
        public string? Notes { get; set; }

        public List<InventoryStockCountItemRequest> Items { get; set; }
    }

    public class InventoryStockCountItemRequest
    {
        public int ItemId { get; set; }
        public decimal ActualQuantity { get; set; }
    }

    public class StockSheetItemResponse
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public decimal SystemQuantity { get; set; }
    }

    public class InventoryCountResponse
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string? Description { get; set; }
        public string? StoreName { get; set; }
        public string? Status { get; set; }
        public string? PerformedBy { get; set; }

        public decimal ShortageQuantity { get; set; }
        public decimal SurplusQuantity { get; set; }

        public decimal ShortageValue { get; set; }
        public decimal SurplusValue { get; set; }

        public bool HasIssues { get; set; }
        public string StatusLabel { get; set; } = "سليم";
    }


    public class InventoryCountDetailsResponse
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string? Notes { get; set; }

        public string StoreName { get; set; }
        public string Status { get; set; }

        public decimal TotalShortage { get; set; }
        public decimal TotalSurplus { get; set; }

        public List<InventoryCountItemResponse> Items { get; set; } = new();
    }
    public class InventoryCountItemResponse
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }

        public decimal SystemQuantity { get; set; }
        public decimal ActualQuantity { get; set; }
        public decimal Difference { get; set; }

        public bool HasIssue { get; set; }
        public string StatusLabel { get; set; }
    }

}
