using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class AccountingTransactionTempConfiguration : IEntityTypeConfiguration<AccountingTransactionTemp>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<AccountingTransactionTemp> builder)
    {
        builder.HasKey(g => g.Id);
        builder.Property(g => g.TransactionType).IsRequired();
        builder.Property(g => g.Debt).HasColumnType("decimal(18,2)");
        builder.Property(g => g.Claim).HasColumnType("decimal(18,2)");
        builder.Property(g => g.Balance).HasColumnType("decimal(18,2)");
        builder.Property(g => g.RelatingId).IsRequired().HasMaxLength(100);
        builder.Property(g => g.UnicKey).IsRequired().HasMaxLength(50);
        builder.Property(g => g.PersonType).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();
        builder.Property(x => x.CompanyId).IsRequired();
    }
}
