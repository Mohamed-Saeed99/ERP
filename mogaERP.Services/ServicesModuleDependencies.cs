using FluentValidation;
using FluentValidation.AspNetCore;
using Mapster;
using Microsoft.Extensions.DependencyInjection;
using mogaERP.Application.Services.HR;
using mogaERP.Domain.Interfaces.AccountingModule;
using mogaERP.Domain.Interfaces.Auth;
using mogaERP.Domain.Interfaces.Common;
using mogaERP.Domain.Interfaces.CRMModule;
using mogaERP.Domain.Interfaces.Dashboard;
using mogaERP.Domain.Interfaces.HR_Module;
using mogaERP.Domain.Interfaces.InventoryModule;
using mogaERP.Domain.Interfaces.ManufacturingModule;
using mogaERP.Domain.Interfaces.Notifications;
using mogaERP.Domain.Interfaces.ProcurementModule;
using mogaERP.Domain.Interfaces.Reports;
using mogaERP.Domain.Interfaces.SalesModule;
using mogaERP.Domain.Interfaces.SettingsModule;
using mogaERP.Domain.Interfaces.TaskManagementModule;
using mogaERP.Services.AccountingModule;
using mogaERP.Services.Services.AccountingModule;
using mogaERP.Services.Services.Auth;
using mogaERP.Services.Services.Common;
using mogaERP.Services.Services.CRMModule;
using mogaERP.Services.Services.Dashboard;
using mogaERP.Services.Services.HR_Module;
using mogaERP.Services.Services.InventoryModule;
using mogaERP.Services.Services.ManufacturingModule;
using mogaERP.Services.Services.Notifications;
using mogaERP.Services.Services.ProcurementModule;
using mogaERP.Services.Services.Reports;
using mogaERP.Services.Services.SalesModule;
using mogaERP.Services.Services.SettingsModule;
using mogaERP.Services.Services.TaskMangementModule;
using System.Reflection;

namespace mogaERP.Services;
public static class ServicesModuleDependencies
{
    public static IServiceCollection AddServicesModuleDependencies(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ISQLHelper, SQLHelper>();


        services.AddScoped<IStoreService, StoreService>();
        services.AddScoped<IItemService, ItemService>();
        services.AddScoped<IItemUnitService, ItemUnitService>();
        services.AddScoped<IItemGroupService, ItemGroupService>();
        services.AddScoped<IMainGroupService, MainGroupService>();
        services.AddScoped<IPurchaseRequestService, PurchaseRequestService>();
        services.AddScoped<ISupplierService, SupplierService>();
        services.AddScoped<IPriceQuotationService, PriceQuotationService>();
        services.AddScoped<IPurchaseOrderService, PurchaseOrderService>();
        services.AddScoped<IStoreTypeService, StoreTypeService>();
        services.AddScoped<IReceiptPermissionService, ReceiptPermissionService>();
        services.AddScoped<IDailyRestrictionService, DailyRestrictionService>();
        services.AddScoped<IJobDepartmentService, JobDepartmentService>();
        services.AddScoped<IDisbursementRequestService, DisbursementRequestService>();
        services.AddScoped<IMaterialIssuePermissionService, MaterialIssuePermissionService>();
        services.AddScoped<IBankService, BankService>();
        services.AddScoped<IAdditionNotificationService, AdditionNotificationService>();
        services.AddScoped<IDebitNoticeService, DebitNoticeService>();
        services.AddScoped<IDailyRestrictionService, DailyRestrictionService>();
        services.AddScoped<IRestrictionTypeService, RestrictionTypeService>();
        services.AddScoped<IJobLevelService, JobLevelService>();
        services.AddScoped<IJobTitleService, JobTitleService>();
        services.AddScoped<IStaffService, StaffService>();
        services.AddScoped<IAttendanceService, AttendanceService>();
        services.AddScoped<IPunishmentService, PunishmentService>();
        services.AddScoped<IFileService, FileService>();
        services.AddScoped<ISalesQuotationService, SalesQuotationService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IAccountTreeService, AccountTreeService>();
        services.AddScoped<IAccountTypeService, AccountTypeService>();
        services.AddScoped<ICostCenterTreeService, CostCenterTreeService>();
        services.AddScoped<IEmployeeAdvancesService, EmployeeAdvancesService>();
        services.AddScoped<IFiscalYearService, FiscalYearService>();
        services.AddScoped<ITreasuryService, TreasuryService>();
        services.AddScoped<ISalesInvoiceService, SalesInvoiceService>();
        services.AddScoped<ITaxServices, TaxService>();
        services.AddScoped<ISupplyReceiptService, SupplyReceiptService>();
        services.AddScoped<ISalesReturnService, SalesReturnService>();
        services.AddScoped<IAccountingGuidanceService, AccountingGuidanceService>();
        services.AddScoped<IDispensePermissionService, DispensePermissionService>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<ITaskManagementService, TaskManagementService>();
        services.AddScoped<ILeadService, LeadService>();
        services.AddScoped<ICallActivityService, CallActivityService>();
        services.AddScoped<IMeetingActivityService, MeetingActivityService>();
        services.AddScoped<IFollowUpActivityService, FollowUpActivityService>();
        services.AddScoped<ICampaignService, CampaignService>();
        services.AddScoped<IContractService, ContractService>();
        services.AddScoped<IVacationService, VacationService>();
        services.AddScoped<IStaffSalariesService, StaffSalariesService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<ISettingsService, SettingsService>();
        services.AddScoped<IInventoryCountService, InventoryCountService>();

        //Add Dashboard Service
        services.AddScoped<IDashboardService, DashboardService>();


        // Add Report Services
        services.AddScoped<IStoreReportService, StoreReportService>();
        services.AddScoped<IAccountReportService, AccountReportService>();
        services.AddScoped<IItemReportService, ItemReportService>();
        services.AddScoped<IKpiService, KPIService>();
        services.AddScoped<IProfitsLossesReportService, ProfitsLossesReportService>();
        services.AddScoped<IEmpSalariesReportService, EmpSalariesReportService>();
        services.AddScoped<IEmpInsuranceTaxReportService, EmpInsuranceTaxReportService>();
        services.AddScoped<IEmployeeRatingReportService, EmployeeRatingReportService>();
        services.AddScoped<ICashFlowReportService, CashFlowReportService>();
        services.AddScoped<ISupplierReportService, SuppliersReportService>();
        services.AddScoped<IEmpTurnoverReportService, EmpTurnoverReportService>();
        services.AddScoped<IVacationReportService, VacationReportService>();
        services.AddScoped<IPunishmentReportService, PunishmentReportService>();
        services.AddScoped<IAttendanceReportService, AttendanceReportService>();
        services.AddScoped<IManufacturingReportService, ManufacturingReportService>();


        // Add Manufuctriong Services
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IManufacturingOrderService, ManufacturingOrderService>();
        // add fluent validation config
        services
            .AddFluentValidationAutoValidation()
            .AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // add mapster configuration
        services.AddMapsterConfig();

        return services;
    }

    private static IServiceCollection AddMapsterConfig(this IServiceCollection services)
    {
        var mappingConfig = TypeAdapterConfig.GlobalSettings;
        mappingConfig.Scan(Assembly.GetExecutingAssembly());

        services.AddSingleton<IMapper>(new Mapper(mappingConfig));

        return services;
    }
}