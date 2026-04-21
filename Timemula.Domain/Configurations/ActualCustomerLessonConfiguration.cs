using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class ActualCustomerLessonConfiguration : IEntityTypeConfiguration<ActualCustomerLesson>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<ActualCustomerLesson> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.CustomerId).IsRequired();
        builder.Property(x => x.LessonPackageId).IsRequired();
        builder.Property(x => x.ClassroomId).IsRequired();
        builder.Property(x => x.EducatorId).IsRequired();
        builder.Property(x => x.StartDate).IsRequired();
        builder.Property(x => x.FinishDate).IsRequired();
        builder.Property(x => x.IsDone).IsRequired().HasDefaultValue(false);
        builder.Property(x => x.LessonId).IsRequired();
        builder.Property(x => x.IsPayedToEducator).HasDefaultValue(false);
        builder.Property(x => x.UnicStrId).HasMaxLength(50);
        builder.Property(x => x.CompanyId).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();

        builder.HasOne(i => i.Customer)
            .WithMany(c => c.ActualCustomerLessons)
            .HasForeignKey(i => i.CustomerId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.Staff)
             .WithMany(c => c.ActualCustomerLessons)
             .HasForeignKey(i => i.EducatorId)
             .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.Company)
           .WithMany(c => c.ActualCustomerLessons)
           .HasForeignKey(i => i.CompanyId)
           .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.Lesson)
            .WithMany(c => c.ActualCustomerLessons)
            .HasForeignKey(i => i.LessonId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.CustomerLesson)
            .WithMany(c => c.ActualCustomerLessons)
            .HasForeignKey(i => i.CustomerLessonDetailId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.LessonPackage)
           .WithMany(c => c.ActualCustomerLessons)
           .HasForeignKey(i => i.LessonPackageId)
           .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.Classroom)
            .WithMany(c => c.ActualCustomerLessons)
            .HasForeignKey(i => i.ClassroomId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
