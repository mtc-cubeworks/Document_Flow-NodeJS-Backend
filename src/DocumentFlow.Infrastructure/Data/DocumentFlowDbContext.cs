using DocumentFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DocumentFlow.Infrastructure.Data;

public class DocumentFlowDbContext : DbContext
{
    public DocumentFlowDbContext(DbContextOptions<DocumentFlowDbContext> options)
        : base(options)
    {
    }

    public DbSet<Department> Departments { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Approver> Approvers { get; set; }
    public DbSet<BankAccount> BankAccounts { get; set; }
    public DbSet<RequisitionSlip> RequisitionSlips { get; set; }
    public DbSet<RequestItem> RequestItems { get; set; }
    public DbSet<RequisitionForPayment> RequisitionsForPayment { get; set; }
    public DbSet<CheckVoucher> CheckVouchers { get; set; }
    public DbSet<Check> Checks { get; set; }
    public DbSet<OtherRequest> OtherRequests { get; set; }
    public DbSet<ApprovalRecord> ApprovalRecords { get; set; }
    public DbSet<Document> Documents { get; set; }
    public DbSet<AdjustmentRequest> AdjustmentRequests { get; set; }
    public DbSet<MaterialIssuanceSlip> MaterialIssuanceSlips { get; set; }
    public DbSet<MaterialItem> MaterialItems { get; set; }
    public DbSet<PersonnelRequest> PersonnelRequests { get; set; }
    public DbSet<PlaneTicketRequest> PlaneTicketRequests { get; set; }
    public DbSet<CashAdvanceAgreement> CashAdvanceAgreements { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all configurations from assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DocumentFlowDbContext).Assembly);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker
            .Entries()
            .Where(e => e.Entity is Domain.Common.BaseEntity && (
                e.State == EntityState.Added || e.State == EntityState.Modified));

        foreach (var entityEntry in entries)
        {
            var entity = (Domain.Common.BaseEntity)entityEntry.Entity;
            entity.UpdatedAt = DateTime.UtcNow;

            if (entityEntry.State == EntityState.Added)
            {
                entity.CreatedAt = DateTime.UtcNow;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
