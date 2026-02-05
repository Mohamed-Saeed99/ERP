using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Entities
{
    public class InventoryCount : BaseEntity
    {
        public int StoreId { get; set; }
        public Store Store { get; set; }
        public DateTime CountDate { get; set; } = DateTime.Now;
        public InventoryCountStatus Status { get; set; } = InventoryCountStatus.Draft;
        public string? Notes { get; set; }
        public int? DailyRestrictionId { get; set; }
        public DailyRestriction? DailyRestriction { get; set; }
        public ICollection<InventoryCountItem> Items { get; set; } = new List<InventoryCountItem>();
    }

    public class InventoryCountItem : BaseEntity
    {
        public int InventoryCountId { get; set; }
        public InventoryCount InventoryCount { get; set; }

        public int ItemId { get; set; }
        public Item Item { get; set; }

        public decimal SystemQuantity { get; set; }
        public decimal ActualQuantity { get; set; }

        public decimal Difference => ActualQuantity - SystemQuantity;
    }

}
