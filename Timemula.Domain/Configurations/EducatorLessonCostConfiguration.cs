using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class EducatorLessonCostConfiguration : IEntityTypeConfiguration<EducatorLessonCost>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<EducatorLessonCost> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.StaffId).IsRequired();
        builder.Property(x => x.Cost).IsRequired().HasColumnType("decimal(18,2)");
        builder.Property(x => x.Description).HasMaxLength(250);
        builder.Property(x => x.CompanyId).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();

        builder.HasOne(i => i.Staff)
          .WithMany(c => c.EducatorLessonCosts)
          .HasForeignKey(i => i.StaffId)
          .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.ActualCustomerLesson)
         .WithMany(c => c.EducatorLessonCosts)
         .HasForeignKey(i => i.ActualCustomerLessonId)
         .IsRequired(false)
         .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.Company)
            .WithMany(c => c.EducatorLessonCosts)
            .HasForeignKey(i => i.CompanyId)
            .OnDelete(DeleteBehavior.NoAction);

    }
}
