using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class PaymentTypeConfiguration : IEntityTypeConfiguration<PaymentType>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<PaymentType> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.PaymentTypeName)
            .IsRequired()
            .HasMaxLength(50);
        builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.CreatedAt)
            .IsRequired();
        builder.Property(x => x.CreatedBy)
            .IsRequired();
        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.HasOne(i => i.Company)
           .WithMany(c => c.PaymentTypes)
           .HasForeignKey(i => i.CompanyId)
           .OnDelete(DeleteBehavior.NoAction);


        builder.HasData(new PaymentType
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            PaymentTypeName = "Nakit",
            IsDeleted = false,
            Id = 1
        }, new PaymentType
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            PaymentTypeName = "Kredi Kartı",
            IsDeleted = false,
            Id = 2
        }, new PaymentType
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            PaymentTypeName = "Havale/EFT",
            IsDeleted = false,
            Id = 3
        });
    }
}
