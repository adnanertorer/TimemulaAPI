using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class LessonConfiguration : IEntityTypeConfiguration<Lesson>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<Lesson> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(x => x.CategoryId).IsRequired();
        builder.Property(x => x.SubCategoryId).IsRequired();
        builder.Property(x => x.LessonName).IsRequired().HasMaxLength(100);
        builder.Property(x => x.LessonPhoto).HasMaxLength(150);
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();
        builder.Property(x => x.CompanyId).IsRequired();

        builder.HasOne(i => i.Company)
          .WithMany(c => c.Lessons)
          .HasForeignKey(i => i.CompanyId)
          .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.Category)
          .WithMany(c => c.Lessons)
          .HasForeignKey(i => i.CategoryId)
          .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.SubCategory)
          .WithMany(c => c.Lessons)
          .HasForeignKey(i => i.SubCategoryId)
          .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.LessonPackages)
           .WithOne(s => s.Lesson)
           .HasForeignKey(s => s.LessonId)
           .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.PackageClassrooms)
           .WithOne(s => s.Lesson)
           .HasForeignKey(s => s.LessonId)
           .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.LessonEducators)
           .WithOne(s => s.Lesson)
           .HasForeignKey(s => s.LessonId)
           .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.CustomerLessons)
          .WithOne(s => s.Lesson)
          .HasForeignKey(s => s.LessonId)
          .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.ActualCustomerLessons)
         .WithOne(s => s.Lesson)
         .HasForeignKey(s => s.LessonId)
         .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(new Lesson
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            Id = 1,
            IsDeleted = false,
            LessonName = "Gitar Dersleri",
            CategoryId = 2,
            LessonPhoto = null,
            SubCategoryId = 7
        });
    }
}
