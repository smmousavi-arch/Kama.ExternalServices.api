using Kama.ExternalService.Module.BankAccountManagement.Domain.ShebaInquiry;
using Microsoft.EntityFrameworkCore;

namespace Kama.ExternalService.Module.BankAccountManagement.Infrastructure.Persistence;

public sealed class BankAccountManagementDbContext : DbContext
{
    public BankAccountManagementDbContext(DbContextOptions<BankAccountManagementDbContext> options)
        : base(options)
    {
    }

    public DbSet<ShebaInquiryEntity> ShebaInquiries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BankAccountManagementDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
