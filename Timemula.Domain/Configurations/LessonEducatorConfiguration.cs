using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class LessonEducatorConfiguration : IEntityTypeConfiguration<LessonEducator>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<LessonEducator> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.StaffId).IsRequired();
        builder.Property(x => x.LessonId).IsRequired();
        builder.Property(x => x.SeansPrice).IsRequired().HasColumnType("decimal(18,2)");
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();
        builder.Property(x => x.CompanyId).IsRequired();

        builder.HasOne(i => i.Company)
           .WithMany(c => c.LessonEducators)
           .HasForeignKey(i => i.CompanyId)
           .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.Staff)
           .WithMany(c => c.LessonEducators)
           .HasForeignKey(i => i.StaffId)
           .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.Lesson)
           .WithMany(c => c.LessonEducators)
           .HasForeignKey(i => i.LessonId)
           .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(new LessonEducator
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            Id = 1,
            IsDeleted = false,
            LessonId = 1,
            IsActive = true,
            SeansPrice = 1500,
            StaffId = 1
        });
    }
}
