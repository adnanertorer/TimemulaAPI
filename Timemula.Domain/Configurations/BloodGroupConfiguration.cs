using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class BloodGroupConfiguration : IEntityTypeConfiguration<BloodGroup>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<BloodGroup> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.BloodGroupName).IsRequired().HasMaxLength(10);
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();

        builder.HasMany(x => x.Customers)
               .WithOne(x => x.BloodGroup)
               .HasForeignKey(x => x.BloodGroupId)
               .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Company)
               .WithMany(x => x.BloodGroups)
               .HasForeignKey(x => x.CompanyId)
               .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(new BloodGroup
        {
            BloodGroupName = "A+",
            IsDeleted = false,
            Id = 1,
            CompanyId = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
        }, new BloodGroup
        {
            BloodGroupName = "A-",
            IsDeleted = false,
            Id = 2,
            CompanyId = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
        }, new BloodGroup
        {
            BloodGroupName = "B+",
            IsDeleted = false,
            Id = 3,
            CompanyId = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
        }, new BloodGroup
        {
            BloodGroupName = "B-",
            IsDeleted = false,
            Id = 4,
            CompanyId = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
        }, new BloodGroup
        {
            BloodGroupName = "0-",
            IsDeleted = false,
            Id = 5,
            CompanyId = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
        }, new BloodGroup
        {
            BloodGroupName = "0+",
            IsDeleted = false,
            Id = 6,
            CompanyId = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
        }, new BloodGroup
        {
            BloodGroupName = "AB+",
            IsDeleted = false,
            Id = 7,
            CompanyId = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
        }, new BloodGroup
        {
            BloodGroupName = "AB-",
            IsDeleted = false,
            Id = 8,
            CompanyId = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
        });
    }
}
