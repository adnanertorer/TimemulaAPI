using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class CashBoxConfiguration : IEntityTypeConfiguration<CashBox>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<CashBox> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.CashBoxName).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Iban).HasMaxLength(30);
        builder.Property(x => x.BankAccountNumber).HasMaxLength(20);
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();
        builder.Property(x => x.CompanyId).IsRequired();

        builder.HasOne(i => i.Company)
            .WithMany(c => c.CashBoxes)
            .HasForeignKey(i => i.CompanyId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.Payments)
            .WithOne(s => s.CashBox)
            .HasForeignKey(s => s.CashBoxId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.DeptCollections)
          .WithOne(s => s.CashBox)
          .HasForeignKey(s => s.CashBoxId)
          .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.CashBoxTransactions)
        .WithOne(s => s.CashBox)
        .HasForeignKey(s => s.CashBoxId)
        .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.EducatorCost)
        .WithOne(s => s.CashBox)
        .HasForeignKey(s => s.CashBoxId)
        .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(new CashBox
        {
            CashBoxName = "Nakit Kasa",
            CashBoxType = 1,
            CompanyId = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            Id = 1,
            IsDeleted = false
        });
    }
}
