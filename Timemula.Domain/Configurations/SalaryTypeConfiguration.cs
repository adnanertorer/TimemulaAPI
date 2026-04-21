using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class SalaryTypeConfiguration : IEntityTypeConfiguration<SalaryType>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<SalaryType> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.SalaryTypeName).IsRequired().HasMaxLength(50);
        builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();

        builder.HasOne(i => i.Company)
            .WithMany(c => c.SalaryTypes)
            .HasForeignKey(i => i.CompanyId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.Staffs)
            .WithOne(s => s.SalaryType)
            .HasForeignKey(s => s.SalaryTypeId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(new SalaryType
        {
            Id = 5,
            SalaryTypeName = "Seans",
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            IsActive = true,
            IsDeleted = false
        });
    }
}
