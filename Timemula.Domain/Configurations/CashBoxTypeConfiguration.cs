using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class CashBoxTypeConfiguration : IEntityTypeConfiguration<CashBoxType>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<CashBoxType> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.CashBoxTypeName)
            .IsRequired()
            .HasMaxLength(50);
        builder.Property(x => x.CreatedAt)
            .IsRequired();
        builder.Property(x => x.CreatedBy)
            .IsRequired();
        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.HasOne(i => i.Company)
           .WithMany(c => c.CashBoxTypes)
           .HasForeignKey(i => i.CompanyId)
           .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(new CashBoxType
        {
            CashBoxTypeName = "Kasa",
            IsDeleted = false,
            CompanyId = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            Id = 1
        }, new CashBoxType
        {
            CashBoxTypeName = "Banka",
            IsDeleted = false,
            CompanyId = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            Id = 2
        });
    }
}
