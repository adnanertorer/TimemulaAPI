using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class ParentTypeConfiguration : IEntityTypeConfiguration<ParentType>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<ParentType> builder)
    {
        builder.HasKey(st => st.Id);
        builder.Property(x => x.CompanyId).IsRequired();
        builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();
        builder.Property(i => i.ParentTypeName)
            .IsRequired()
            .HasMaxLength(150);

        builder.HasOne(i => i.Company)
           .WithMany(c => c.ParentTypes)
           .HasForeignKey(i => i.CompanyId)
           .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.Customers)
            .WithOne(s => s.ParentType)
            .HasForeignKey(s => s.ParentTypeId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(new ParentType
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            ParentTypeName = "Anne",
            IsDeleted = false,
            Id = 1
        }, new ParentType
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            ParentTypeName = "Baba",
            IsDeleted = false,
            Id = 2
        }, new ParentType
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            ParentTypeName = "Diğer",
            IsDeleted = false,
            Id = 3
        });
    }
}
