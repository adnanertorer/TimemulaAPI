using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class SubCategoryConfiguration : IEntityTypeConfiguration<SubCategory>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<SubCategory> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.SubCategoryName)
            .IsRequired()
            .HasMaxLength(50);
        builder.Property(x => x.CategoryId).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();
        builder.Property(x => x.CompanyId).IsRequired();

        builder.HasOne(i => i.Company)
           .WithMany(c => c.SubCategories)
           .HasForeignKey(i => i.CompanyId)
           .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.Category)
          .WithMany(c => c.SubCategories)
          .HasForeignKey(i => i.CategoryId)
          .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(c => c.LessonPackages)
            .WithOne(sc => sc.SubCategory)
            .HasForeignKey(sc => sc.SubCategoryId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(c => c.Lessons)
            .WithOne(sc => sc.SubCategory)
            .HasForeignKey(sc => sc.SubCategoryId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(new SubCategory
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CompanyId = 1,
            CategoryId = 1,
            CreatedBy = 1,
            Id = 1,
            IsDeleted = false,
            SubCategoryName = "Yoga"
        }, new SubCategory
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CompanyId = 1,
            CategoryId = 1,
            CreatedBy = 1,
            Id = 2,
            IsDeleted = false,
            SubCategoryName = "Plates"
        }, new SubCategory
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CompanyId = 1,
            CategoryId = 1,
            CreatedBy = 1,
            Id = 3,
            IsDeleted = false,
            SubCategoryName = "Fitness"
        }, new SubCategory
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CompanyId = 1,
            CategoryId = 1,
            CreatedBy = 1,
            Id = 4,
            IsDeleted = false,
            SubCategoryName = "Tenis"
        }, new SubCategory
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CompanyId = 1,
            CategoryId = 1,
            CreatedBy = 1,
            Id = 5,
            IsDeleted = false,
            SubCategoryName = "Yüzme"
        }, new SubCategory
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CompanyId = 1,
            CategoryId = 2,
            CreatedBy = 1,
            Id = 6,
            IsDeleted = false,
            SubCategoryName = "Klasik Gitar"
        }, new SubCategory
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CompanyId = 1,
            CategoryId = 2,
            CreatedBy = 1,
            Id = 7,
            IsDeleted = false,
            SubCategoryName = "Elektro Gitar"
        }, new SubCategory
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CompanyId = 1,
            CategoryId = 2,
            CreatedBy = 1,
            Id = 8,
            IsDeleted = false,
            SubCategoryName = "Bass Gitar"
        }, new SubCategory
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CompanyId = 1,
            CategoryId = 2,
            CreatedBy = 1,
            Id = 9,
            IsDeleted = false,
            SubCategoryName = "Davul"
        }, new SubCategory
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CompanyId = 1,
            CategoryId = 2,
            CreatedBy = 1,
            Id = 10,
            IsDeleted = false,
            SubCategoryName = "Şan"
        }, new SubCategory
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CompanyId = 1,
            CategoryId = 2,
            CreatedBy = 1,
            Id = 11,
            IsDeleted = false,
            SubCategoryName = "Konservatuar"
        }, new SubCategory
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CompanyId = 1,
            CategoryId = 3,
            CreatedBy = 1,
            Id = 12,
            IsDeleted = false,
            SubCategoryName = "İngilizce"
        }, new SubCategory
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CompanyId = 1,
            CategoryId = 3,
            CreatedBy = 1,
            Id = 13,
            IsDeleted = false,
            SubCategoryName = "Fransızca"
        }, new SubCategory
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CompanyId = 1,
            CategoryId = 3,
            CreatedBy = 1,
            Id = 14,
            IsDeleted = false,
            SubCategoryName = "Almanca"
        }, new SubCategory
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CompanyId = 1,
            CategoryId = 4,
            CreatedBy = 1,
            Id = 15,
            IsDeleted = false,
            SubCategoryName = "Diş Hekimliği"
        });
    }
}
