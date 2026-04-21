using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class CompanyConfigurations : IEntityTypeConfiguration<Company>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.CompanyName).IsRequired().HasMaxLength(100);
        builder.Property(x => x.CompanyPhone).IsRequired().HasMaxLength(20);
        builder.Property(x => x.CompanyAddress).IsRequired().HasMaxLength(500);
        builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.CompanyLogo).HasMaxLength(250);
        builder.Property(x => x.CityId).IsRequired();
        builder.Property(x => x.DistrictId).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();

        builder.ToTable("Companies");

        builder.HasMany(x => x.Users)
               .WithOne(x => x.Company)
               .HasForeignKey(x => x.CompanyId)
               .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.City)
               .WithMany(x => x.Companies)
               .HasForeignKey(x => x.CityId)
               .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.District)
               .WithMany(x => x.Companies)
               .HasForeignKey(x => x.DistrictId)
               .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(new Company
        {
            Id = 1,
            CompanyName = "Demo Şirket",
            CompanyPhone = "5333333333",
            CompanyAddress = "Demo Adres",
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CityId = 34,
            DistrictId = 1023,
            IsActive = true,
            IsDeleted = false
        });
    }
}
