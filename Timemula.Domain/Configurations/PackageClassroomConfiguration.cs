using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class PackageClassroomConfiguration : IEntityTypeConfiguration<PackageClassroom>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<PackageClassroom> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(x => x.ClassroomId).IsRequired();
        builder.Property(x => x.LessonId).IsRequired();
        builder.Property(x => x.MinCapacity).IsRequired();
        builder.Property(x => x.MaxCapacity).IsRequired();
        builder.Property(x => x.Priority).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();
        builder.Property(x => x.CompanyId).IsRequired();

        builder.HasOne(i => i.Company)
          .WithMany(c => c.PackageClassrooms)
          .HasForeignKey(i => i.CompanyId)
          .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.Classroom)
          .WithMany(c => c.PackageClassrooms)
          .HasForeignKey(i => i.ClassroomId)
          .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.Lesson)
         .WithMany(c => c.PackageClassrooms)
         .HasForeignKey(i => i.LessonId)
         .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(new PackageClassroom
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            ClassroomId = 1,
            Id = 1,
            IsDeleted = false,
            LessonId = 1,
            MaxCapacity = 10,
            MinCapacity = 1,
            Priority = 1
        });
    }
}
