using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class StaffTypeConfiguration : IEntityTypeConfiguration<StaffType>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<StaffType> builder)
    {
        builder.HasKey(st => st.Id);
        builder.Property(x => x.CompanyId).IsRequired();
        builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();
        builder.Property(i => i.StaffTypeName)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasOne(i => i.Company)
            .WithMany(c => c.StaffTypes)
            .HasForeignKey(i => i.CompanyId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.Staffs)
            .WithOne(s => s.StaffType)
            .HasForeignKey(s => s.StaffTypeId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.AccountingTransactions)
            .WithOne(at => at.StaffType)
            .HasForeignKey(at => at.PersonType)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(new StaffType
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            StaffTypeName = "Eğitmen",
            IsDeleted = false,
            Id = 1
        }, new StaffType
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            StaffTypeName = "Yönetici",
            IsDeleted = false,
            Id = 3
        }, new StaffType
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            StaffTypeName = "Stajer",
            IsDeleted = false,
            Id = 7
        }, new StaffType
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            StaffTypeName = "Muhasebe",
            IsDeleted = false,
            Id = 2
        }, new StaffType
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            StaffTypeName = "Temizlik Personeli",
            IsDeleted = false,
            Id = 4
        }, new StaffType
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            StaffTypeName = "Diğer",
            IsDeleted = false,
            Id = 6
        });
    }
}
