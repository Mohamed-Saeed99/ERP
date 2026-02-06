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
        public int OperatingExpensesAccountId { get; set; }
        public int WageExpensesAccountId { get; set; }
        public int ProductionStoreAccountId { get; set; }
        public int COGSAccountId { get; set; }

        public int MainStoreId { get; set; }
        public int InventoryGainAccountId { get; set; }
        public int InventoryLossAccountId { get; set; }
        public int SuppliersAccountId { get; set; }
        public int ClientsAccountId { get; set; }
        public int RevenueExpenditureAccountId { get; set; }
        public int SalesReturnAccountId { get; set; }
        public int VATReturnAccountId { get; set; }
        public int COGSReturnAccountId { get; set; }


        // Performance
        public decimal Benchmark { get; set; }
    }

}
