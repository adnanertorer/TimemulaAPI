using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class StaffConfiguration : IEntityTypeConfiguration<Staff>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<Staff> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.IdentityNumber).HasMaxLength(11);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(50);
        builder.Property(x => x.Surname).IsRequired().HasMaxLength(50);
        builder.Property(x => x.Gsm).IsRequired().HasMaxLength(20);
        builder.Property(x => x.Email).IsRequired().HasMaxLength(60);
        builder.Property(x => x.IsTeacher).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.Address).HasMaxLength(250);
        builder.Property(x => x.StaffTypeId).IsRequired();
        builder.Property(x => x.SalaryTypeId).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();
        builder.Property(x => x.CompanyId).IsRequired();

        builder.HasOne(i => i.Company)
           .WithMany(c => c.Staffs)
           .HasForeignKey(i => i.CompanyId)
           .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.SalaryType)
           .WithMany(c => c.Staffs)
           .HasForeignKey(i => i.SalaryTypeId)
           .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.StaffType)
           .WithMany(c => c.Staffs)
           .HasForeignKey(i => i.StaffTypeId)
           .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.CustomerLessons)
           .WithOne(s => s.Staff)
           .HasForeignKey(s => s.EducatorId)
           .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.LessonEducators)
           .WithOne(s => s.Staff)
           .HasForeignKey(s => s.StaffId)
           .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.EducatorClassrooms)
          .WithOne(s => s.Staff)
          .HasForeignKey(s => s.EducatorId)
          .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.CustomerPackageBasicInfos)
         .WithOne(s => s.Staff)
         .HasForeignKey(s => s.StaffId)
         .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.ActualCustomerLessons)
         .WithOne(s => s.Staff)
         .HasForeignKey(s => s.EducatorId)
         .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.EducatorLessonCosts)
        .WithOne(s => s.Staff)
        .HasForeignKey(s => s.StaffId)
        .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.MeetingRequests)
       .WithOne(s => s.Staff)
       .HasForeignKey(s => s.RelationStaff)
       .IsRequired(false)
       .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(new Staff
        {
            Address = "Demo Adres",
            BirthDate = new DateTime(1980, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc),
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            Email = "DonaldBWhittaker@armyspy.com",
            Gsm = "817-768-5006",
            Id = 1,
            IsActive = true,
            IsDeleted = false,
            IsTeacher = true,
            Name = "Donald",
            SalaryAmount = 0,
            SalaryTypeId = 5,
            StaffTypeId = 1,
            Surname = "Whittaker",
            WorkStarDateTime = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc)
        });
    }
}
