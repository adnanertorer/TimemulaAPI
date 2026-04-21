using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class CashBoxTransactionTypeConfiguration : IEntityTypeConfiguration<CashBoxTransactionType>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<CashBoxTransactionType> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.TransactionType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.CreatedBy)
            .IsRequired();

        builder.Property(x => x.IsDeleted)
            .IsRequired();

        builder.HasMany(x => x.CashBoxTransactions)
            .WithOne(x => x.CashBoxTransactionType)
            .HasForeignKey(x => x.TransactionTypeId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(new CashBoxTransactionType
        {
            Id = 1,
            TransactionType = "Gelir",
            CompanyId = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            IsDeleted = false
        }, new CashBoxTransactionType
        {
            Id = 2,
            TransactionType = "Gider",
            CompanyId = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            IsDeleted = false
        });
    }
}
