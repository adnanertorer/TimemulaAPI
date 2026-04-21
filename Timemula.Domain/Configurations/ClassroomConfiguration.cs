using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class ClassroomConfiguration : IEntityTypeConfiguration<Classroom>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<Classroom> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.ClassromName).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Quta).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();
        builder.Property(x => x.CompanyId).IsRequired();

        builder.HasOne(i => i.Company)
           .WithMany(c => c.Classrooms)
           .HasForeignKey(i => i.CompanyId)
           .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.SubServiceClassrooms)
           .WithOne(s => s.Classroom)
           .HasForeignKey(s => s.ClassroomId)
           .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.CustomerLessons)
          .WithOne(s => s.Classroom)
          .HasForeignKey(s => s.ClassroomId)
          .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.PackageClassrooms)
         .WithOne(s => s.Classroom)
         .HasForeignKey(s => s.ClassroomId)
         .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.EducatorClassrooms)
         .WithOne(s => s.Classroom)
         .HasForeignKey(s => s.ClassroomId)
         .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.CustomerPackageBasicInfos)
        .WithOne(s => s.Classroom)
        .HasForeignKey(s => s.ClassroomId)
        .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.ActualCustomerLessons)
       .WithOne(s => s.Classroom)
       .HasForeignKey(s => s.ClassroomId)
       .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(new Classroom
        {
            ClassromName = "Gitar Dersi Sınıfı",
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            Id = 1,
            IsDeleted = false,
            IsActive = true,
            Quta = 10
        });
    }
}
