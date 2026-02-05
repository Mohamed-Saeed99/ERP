using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Contracts.SettingsModule
{
    public class SystemConfigurationDTO
    {
        // Accounting
        public int ShiftRevenueAccountId { get; set; }
        public int MainStoreId { get; set; }
        public int InventoryGainAccountId { get; set; }
        public int InventoryLossAccountId { get; set; }
        public int SuppliersAccountId { get; set; }
        public int DoctorsAccountId { get; set; }
        public int RevenueExpenditureAccountId { get; set; }

        // Performance
        public decimal Benchmark { get; set; }
    }

}
