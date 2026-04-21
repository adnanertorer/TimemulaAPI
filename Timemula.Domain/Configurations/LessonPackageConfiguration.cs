using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class LessonPackageConfiguration : IEntityTypeConfiguration<LessonPackage>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<LessonPackage> builder)
    {

        builder.HasKey(c => c.Id);
        builder.Property(x => x.CategoryId).IsRequired();
        builder.Property(x => x.SubCategoryId).IsRequired();
        builder.Property(x => x.LessonId).IsRequired();
        builder.Property(x => x.LessonPackageName).IsRequired().HasMaxLength(150);
        builder.Property(x => x.SeanceCount).IsRequired();
        builder.Property(x => x.UnitPrice).IsRequired().HasColumnType("decimal(18,2)");
        builder.Property(x => x.SeancePrice).IsRequired().HasColumnType("decimal(18,2)");
        builder.Property(x => x.Discount).IsRequired().HasColumnType("decimal(18,2)");
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.MaxCapacity).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();
        builder.Property(x => x.CompanyId).IsRequired();

        builder.HasOne(i => i.Company)
         .WithMany(c => c.LessonPackages)
         .HasForeignKey(i => i.CompanyId)
         .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.SubCategory)
        .WithMany(c => c.LessonPackages)
        .HasForeignKey(i => i.SubCategoryId)
        .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.Category)
        .WithMany(c => c.LessonPackages)
        .HasForeignKey(i => i.CategoryId)
        .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.ParticipantType)
        .WithMany(c => c.LessonPackages)
        .HasForeignKey(i => i.ParticipantTypeId)
        .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.Participant)
       .WithMany(c => c.LessonPackages)
       .HasForeignKey(i => i.ParticipantId)
       .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.Lesson)
      .WithMany(c => c.LessonPackages)
      .HasForeignKey(i => i.LessonId)
      .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(x => x.CustomerLessons)
               .WithOne(x => x.LessonPackage)
               .HasForeignKey(x => x.LessonPackageId)
               .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(x => x.CustomerPackageBasicInfos)
             .WithOne(x => x.LessonPackage)
             .HasForeignKey(x => x.LessonPackageId)
             .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(x => x.ActualCustomerLessons)
             .WithOne(x => x.LessonPackage)
             .HasForeignKey(x => x.LessonPackageId)
             .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(new LessonPackage
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            Description = "İleri Seviye Elektro Gitar Dersi",
            Id = 1,
            IsActive = true,
            IsDeleted = false,
            Duration = 45,
            LessonPackageName = "İleri Seviye Elektro Gitar Dersi",
            CategoryId = 2,
            Discount = 10,
            LessonId = 1,
            MaxCapacity = 10,
            ParticipantId = 1,
            ParticipantTypeId = 1,
            SeanceCount = 45,
            SeancePrice = 67500m,
            UnitPrice = 1500m,
            SubCategoryId = 7
        });
    }
}
