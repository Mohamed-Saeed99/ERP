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
        Purchases,
        Sales,
        Inventory,
        Manufacturing,
        Finance,
        HR,
        CRM,
        Reports,
        Settings,
        Administration
    }
    public enum SystemDepartment
    {
        Admin,
        Finance,
        Inventory,
        Sales,
        HR,
        Manufacturing,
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
        // ================= Settings =================
        InsuranceCompanies,
        Suppliers,
        MedicalDepartments,
        MedicalServicesList,
        DoctorsList,
        Floors,
        Rooms,
        Beds,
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
