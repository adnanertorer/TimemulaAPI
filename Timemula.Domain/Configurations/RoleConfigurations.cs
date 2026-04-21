using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class RoleConfigurations : IEntityTypeConfiguration<Role>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.Property(x => x.CreatedBy).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CompanyId).IsRequired();

        builder.ToTable("Roles");

        builder.HasData(new Role
        {
            CreatedBy = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 1,
            IsDeleted = false,
            Name = "Admin User",
            Code = "Admin",
            CompanyId = 1,
            Description = "Administrator role with full permissions."
        }, new Role
        {
            CreatedBy = 2,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 2,
            IsDeleted = false,
            Name = "Member User",
            Code = "Member",
            CompanyId = 1,
            Description = "Regular user role with limited permissions."
        });
    }
}
