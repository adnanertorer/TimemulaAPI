using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class CashBoxTransactionConfiguration : IEntityTypeConfiguration<CashBoxTransaction>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<CashBoxTransaction> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.CashBoxId).IsRequired();
        builder.Property(x => x.Cost).IsRequired().HasColumnType("decimal(18,2)");
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();

        builder.HasOne(x => x.Company)
          .WithMany(x => x.CashBoxTransactions)
          .HasForeignKey(x => x.CompanyId)
          .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.CashBox)
          .WithMany(x => x.CashBoxTransactions)
          .HasForeignKey(x => x.CashBoxId)
          .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.CashBoxTransactionType)
          .WithMany(x => x.CashBoxTransactions)
          .HasForeignKey(x => x.TransactionTypeId)
          .IsRequired(false)
          .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.CustomerLesson)
          .WithMany(x => x.CashBoxTransactions)
          .HasForeignKey(x => x.SeanceId)
          .IsRequired(false)
          .OnDelete(DeleteBehavior.NoAction);
    }
}
