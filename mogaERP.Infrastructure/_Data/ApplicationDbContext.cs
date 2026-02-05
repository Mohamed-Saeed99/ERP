using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using mogaERP.Domain.Interfaces.Common;
using mogaERP.Infrastructure._Data.Configurations;
using System.Reflection;

namespace mogaERP.Infrastructure._Data;
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ICurrentUserService currentUserService) : IdentityDbContext<ApplicationUser>(options)
{
    private readonly ICurrentUserService _currentUserService = currentUserService;

    public DbSet<Store> Stores { get; set; }
    public DbSet<Item> Items { get; set; }
    public DbSet<ItemBatch> ItemBatches { get; set; }
    public DbSet<ItemAverageCost> ItemAverageCosts { get; set; } = default!;
    public DbSet<ItemUnit> ItemUnits { get; set; }
    public DbSet<ItemGroup> ItemGroups { get; set; }
    public DbSet<MainGroup> MainGroups { get; set; }
    public DbSet<PurchaseRequest> PurchaseRequests { get; set; }
    public DbSet<PurchaseRequestItem> PurchaseRequestItems { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<PriceQuotation> PriceQuotations { get; set; }
    public DbSet<PriceQuotationItem> PriceQuotationItems { get; set; }
    public DbSet<PurchaseOrder> PurchaseOrders { get; set; }
    public DbSet<PurchaseOrderItem> PurchaseOrderItems { get; set; }
    public DbSet<ReceiptPermission> ReceiptPermissions { get; set; }
    public DbSet<ReceiptPermissionItem> ReceiptPermissionItems { get; set; }
    public DbSet<ReceiptPayment> ReceiptPayment { get; set; }
    public DbSet<InvoicePayment> InvoicePayment { get; set; }
    public DbSet<DailyRestriction> DailyRestrictions { get; set; }
    public DbSet<DailyRestrictionDetail> DailyRestrictionDetails { get; set; }
    public DbSet<StoreType> StoreTypes { get; set; }
    public DbSet<AccountTree> AccountTrees { get; set; }
    public DbSet<AccountType> AccountTypes { get; set; }
    public DbSet<AccountingGuidance> AccountingGuidances { get; set; }
    public DbSet<CostCenterTree> CostCenterTrees { get; set; }
    public DbSet<JobDepartment> JobDepartments { get; set; }
    public DbSet<UserFeature> StaffFeature => Set<UserFeature>();
    public DbSet<SystemSetting> SystemSetting => Set<SystemSetting>();
    public DbSet<InventoryCount> InventoryCount => Set<InventoryCount>();
    public DbSet<InventoryCountItem> InventoryCountItem => Set<InventoryCountItem>();

    public DbSet<DisbursementRequestItem> DisbursementRequestItems { get; set; }
    public DbSet<DisbursementRequest> DisbursementRequests { get; set; }
    public DbSet<MaterialIssuePermission> MaterialIssuePermissions { get; set; }
    public DbSet<MaterialIssueItem> MaterialIssueItems { get; set; }
    public DbSet<Bank> Banks { get; set; }
    public DbSet<AdditionNotice> AdditionNotices { get; set; }


    public DbSet<JobType> JobTypes { get; set; }
    public DbSet<JobTitle> JobTitles { get; set; }
    public DbSet<JobLevel> JobLevels { get; set; }
    public DbSet<Branch> Branches { get; set; }
    public DbSet<Staff> Staff { get; set; }
    public DbSet<Attendance> Attendances { get; set; }
    public DbSet<StaffAttachments> StaffAttachments { get; set; }
    public DbSet<EmployeeAdvance> EmployeeAdvances { get; set; }
    public DbSet<AttendanceSalary> AttendanceSalaries { get; set; }
    public DbSet<Customer> Customers { get; set; }

    public DbSet<Punishment> Punishments { get; set; }

    // Sales Module
    public DbSet<SalesQuotation> SalesQuotations { get; set; }
    public DbSet<PaymentTerm> PaymentTerms { get; set; }
    public DbSet<QuotationItem> QuotationItems { get; set; }
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<InvoiceItem> InvoiceItems { get; set; }
    public DbSet<Tax> Taxes { get; set; }

    public DbSet<SalesReturns> SalesReturns { get; set; }
    public DbSet<ReturnItem> ReturnItems { get; set; }
    // End Sales Module

    public DbSet<AdvanceType> AdvanceTypes { get; set; }
    public DbSet<FiscalYear> FiscalYears { get; set; }
    public DbSet<Treasury> Treasuries { get; set; }
    public DbSet<TreasuryMovement> TreasuryMovements { get; set; }
    public DbSet<TreasuryOperation> TreasuryOperations { get; set; }
    public DbSet<StaffTreasury> StaffTreasuries { get; set; }
    public DbSet<SupplyReceipt> SupplyReceipts { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<DispensePermission> DispensePermissions { get; set; }
    public DbSet<Vacation> Vacations { get; set; }
    public DbSet<EmployeeSalary> EmployeeSalaries { get; set; }


    // CRM Module
    public DbSet<Accounts> Accounts { get; set; }
    public DbSet<Leads> Leads { get; set; }
    public DbSet<Opportunities> Opportunities { get; set; }
    public DbSet<Contacts> Contacts { get; set; }
    public DbSet<Tickets> Tickets { get; set; }
    public DbSet<TicketMessages> TicketMessages { get; set; }
    public DbSet<CallActivity> CallActivities { get; set; }
    public DbSet<MeetingActivity> MeetingActivities { get; set; }
    public DbSet<FollowUpActivity> FollowUpActivities { get; set; }
    public DbSet<CallQueue> CallQueues { get; set; }
    public DbSet<CallCenterSettings> CallCenterSettings { get; set; }
    public DbSet<CallLogs> CallLogs { get; set; }

    public DbSet<ClientCampaign> ClientCampaign { get; set; }
    public DbSet<Campaign> Campaign { get; set; }

    // End CRM Module

    public DbSet<TaskManagement> TaskManagements { get; set; }
    public DbSet<ProjectAttachment> ProjectAttachments { get; set; }

    public DbSet<TaskAttachment> TaskAttachments { get; set; }
    public DbSet<Notification> Notifications { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        modelBuilder.Entity<InvoiceItem>()
            .HasOne(ii => ii.WithholdingTax)
            .WithMany()
            .HasForeignKey(ii => ii.WithholdingTaxId)
            .OnDelete(DeleteBehavior.Restrict);
        var cascadeFKs = modelBuilder.Model.GetEntityTypes()
            .SelectMany(t => t.GetForeignKeys())
            .Where(fk => fk.DeleteBehavior == DeleteBehavior.Cascade && !fk.IsOwnership);

        foreach (var fk in cascadeFKs)
            fk.DeleteBehavior = DeleteBehavior.Restrict;

        modelBuilder.ApplyConfiguration(new TaskAttachmentConfiguration());
        modelBuilder.ApplyConfiguration(new TaskStaffConfiguration());

        base.OnModelCreating(modelBuilder);

    }


    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries<BaseEntity>();

        foreach (var entityEntry in entries)
        {
            var currentUserId = _currentUserService.UserId!;

            if (entityEntry.State == EntityState.Added)
            {
                if (!string.IsNullOrWhiteSpace(currentUserId))
                    entityEntry.Property(e => e.CreatedById).CurrentValue = currentUserId;
            }
            else if (entityEntry.State == EntityState.Modified)
            {
                if (!string.IsNullOrWhiteSpace(currentUserId))
                    entityEntry.Property(e => e.UpdatedById).CurrentValue = currentUserId;

                entityEntry.Property(e => e.UpdatedOn).CurrentValue = DateTime.UtcNow;
            }

        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
