using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.CitizenIdentityNumber).HasMaxLength(11);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(50);
        builder.Property(x => x.Surname).IsRequired().HasMaxLength(50);
        builder.Property(x => x.Phone).HasMaxLength(20);
        builder.Property(x => x.Gsm).IsRequired().HasMaxLength(20);
        builder.Property(x => x.Email).IsRequired().HasMaxLength(60);
        builder.Property(x => x.Address).HasMaxLength(250);
        builder.Property(x => x.BirthPlace).HasMaxLength(150);
        builder.Property(x => x.InstagramAddress).HasMaxLength(150);
        builder.Property(x => x.FacebookAddress).HasMaxLength(150);
        builder.Property(x => x.LinkedinAddress).HasMaxLength(150);
        builder.Property(x => x.Disease).HasMaxLength(500);
        builder.Property(x => x.ParentName).HasMaxLength(50);
        builder.Property(x => x.ParentSurname).HasMaxLength(50);
        builder.Property(x => x.ParentEmail).HasMaxLength(60);
        builder.Property(x => x.ParentProf).HasMaxLength(150);
        builder.Property(x => x.RefreshToken).HasMaxLength(250);
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();

        builder.HasOne(x => x.BloodGroup)
         .WithMany(x => x.Customers)
         .HasForeignKey(x => x.BloodGroupId)
         .IsRequired(false)
         .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.SearchResource)
         .WithMany(x => x.Customers)
         .HasForeignKey(x => x.SearchResourceId)
         .IsRequired(false)
         .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.ParentType)
        .WithMany(x => x.Customers)
        .HasForeignKey(x => x.ParentTypeId)
        .IsRequired(false)
        .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Company)
        .WithMany(x => x.Customers)
        .HasForeignKey(x => x.CompanyId)
        .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(new Customer
        {
            Address = "25 Union St Boston Massachusetts 02108",
            Id = 1,
            CompanyId = 1,
            BirthDate = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            BirthPlace = "Istanbul",
            BloodGroupId = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            Email = "JasonSMcMillan@armyspy.com",
            EmailRequest = true,
            Gender = 1,
            Gsm = "5335555555",
            IsActive = true,
            IsAdult = true,
            IsDeleted = false,
            Name = "Jason",
            Phone = "5335555555",
            SearchResourceId = 1,
            SmsRequest = false,
            Surname = "McMillan"
        });
    }
}
