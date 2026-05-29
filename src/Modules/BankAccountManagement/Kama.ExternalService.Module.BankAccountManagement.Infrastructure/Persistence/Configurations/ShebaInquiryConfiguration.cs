using Kama.ExternalService.Module.BankAccountManagement.Domain.ShebaInquiry;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kama.ExternalService.Module.BankAccountManagement.Infrastructure.Persistence.Configurations;

internal sealed class ShebaInquiryConfiguration : IEntityTypeConfiguration<ShebaInquiryEntity>
{
    public void Configure(EntityTypeBuilder<ShebaInquiryEntity> builder)
    {
        builder.ToTable("ShebaInquiries", "CentralBank");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.NationalId)
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(x => x.LegalId)
            .HasMaxLength(11);

        builder.Property(x => x.ShebaId)
            .HasMaxLength(26)
            .IsRequired();

        builder.Property(x => x.XTraceId)
            .HasMaxLength(100);

        builder.Property(x => x.AccountOwnerType)
            .IsRequired();

        builder.Property(x => x.InquiryDate)
            .IsRequired();

        builder.HasIndex(x => new { x.NationalId, x.ShebaId })
            .HasDatabaseName("IX_ShebaInquiries_NationalId_ShebaId");

        builder.HasIndex(x => new { x.LegalId, x.ShebaId })
            .HasDatabaseName("IX_ShebaInquiries_LegalId_ShebaId");

        builder.HasIndex(x => x.InquiryDate)
            .HasDatabaseName("IX_ShebaInquiries_InquiryDate");
    }
}
