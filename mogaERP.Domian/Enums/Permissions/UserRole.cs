using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Enums.Permissions
{
    public enum UserRole
    {
        Manager = 1,
        Employee = 2
    }

    public enum AppPage
    {
        Purchases = 1,
        Inventory = 2,
        Sales = 3,
        Manufacturing = 4,
        Finance = 5,
        HR = 6,
        CRM = 7,
        Reports = 8,
        Settings = 9,
        TaskManagement = 10,
    }
    public enum SystemDepartment
    {
        Admin,
        Finance,
        Inventory,
        Sales,
        HR,
        Manufacturing,
        CRM,
    }

    public enum AppFeature
    {
        // ================= Purchases =================
        PurchasesDashboard,
        PurchaseRequests,
        PurchaseOrders,
        PriceQuotes,
        // ================= Stores =================
        StoresDashboard,
        ReceiveVouchers,
        IssueRequests,
        IssueVouchers,
        StockCounts,
        // ================= Sales =================
        SalesDashboard,
        PriceQuotations,
        SalesInvoices,
        SalesReturn,
        // ================= Manufacturing =================
        ManufacturingDashboard,
        ManufacturingSettings,
        ManufacturingOrders,
        Manufacturingroccess,
        // ================= Finance =================
        FinanceDashboard,
        TreasuryIndex,
        TreasurySupplyReceipt,
        TreasuryExchangePermission,
        AddNotice,
        DeductNotice,
        JournalEntries,
        // ================= HR =================
        StaffList,
        StaffAdd,
        StaffEdit,
        StaffClassification,
        DepartmentAdmin,
        JobManagement,
        Attendance,
        Penalties,
        Vacations,
        Advances,
        Salaries,
        // ================= CRM =================
        Leads,
        Meetings,
        Calls,
        FollowUps,
        // ================= Settings =================
        Clients,
        Suppliers,
        MainGroups,
        ItemGroups,
        Units,
        Items,
        StoreTypes,
        Stores,
        AccountTree,
        CostCenterTree,
        Treasuries,
        Banks,
        FiscalYears,
        PermissionsManagement,
        AppsManagement,
        // ================= System =================
        FullAccess
    }
}
