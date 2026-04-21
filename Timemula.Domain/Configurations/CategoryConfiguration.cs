using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.CategoryName)
            .IsRequired()
            .HasMaxLength(50);
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();
        builder.Property(x => x.CompanyId).IsRequired();

        builder.HasOne(i => i.Company)
           .WithMany(c => c.Categories)
           .HasForeignKey(i => i.CompanyId)
           .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(c => c.SubCategories)
            .WithOne(sc => sc.Category)
            .HasForeignKey(sc => sc.CategoryId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(c => c.LessonPackages)
           .WithOne(sc => sc.Category)
           .HasForeignKey(sc => sc.CategoryId)
           .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(c => c.Lessons)
           .WithOne(sc => sc.Category)
           .HasForeignKey(sc => sc.CategoryId)
           .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(new Category
        {
            CategoryName = "Spor",
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            Id = 1,
            IsDeleted = false
        }, new Category
        {
            CategoryName = "Müzik",
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            Id = 2,
            IsDeleted = false
        }, new Category
        {
            CategoryName = "Yabancı Dil",
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            Id = 3,
            IsDeleted = false
        }, new Category
        {
            CategoryName = "Sağlık",
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            Id = 4,
            IsDeleted = false
        });
    }
}
