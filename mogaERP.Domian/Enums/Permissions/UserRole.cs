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
        PatientList,
        Admissions,
        AppointmentList,
        Emergency,
        Laboratory,
        Radiology,

        Purchases,
        Stores,

        HRManagment,

        FinanceManagment,

        Reports,

        Settings,
        Permissions
    }
    public enum SystemDepartment
    {
        // TODO
        Reception = 1,
        Finance = 2,
        Stores = 3,
        HR = 4,
        Medical = 5,
        Admin = 6
    }
    public enum AppFeature
    {
        // ================= Reception =================
        ViewPatients,
        ViewAdmissions,
        ViewAppointments,
        EmergencyReception,
        LaboratoryList,
        RadiologyList,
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
