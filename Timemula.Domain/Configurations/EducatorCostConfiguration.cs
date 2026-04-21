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

public sealed class EducatorCostConfiguration : IEntityTypeConfiguration<EducatorCost>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<EducatorCost> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.EducatorId).IsRequired();
        builder.Property(x => x.PackageId).IsRequired();
        builder.Property(x => x.LessonId).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(250);
        builder.Property(x => x.TransactionTypeId).IsRequired();
        builder.Property(x => x.SeanceId).IsRequired();
        builder.Property(x => x.ApproveType).IsRequired();
        builder.Property(x => x.Cost).IsRequired().HasColumnType("decimal(18,2)");
        builder.Property(x => x.CreatedAt);
        builder.Property(x => x.UpdatedAt);
        builder.Property(x => x.CompanyId);

        builder.HasOne(i => i.Staff)
            .WithMany(c => c.EducatorCosts)
            .HasForeignKey(i => i.EducatorId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.LessonPackage)
            .WithMany(c => c.EducatorCosts)
            .HasForeignKey(i => i.EducatorId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.Lesson)
            .WithMany(c => c.EducatorCosts)
            .HasForeignKey(i => i.EducatorId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.CashBox)
            .WithMany(c => c.EducatorCost)
            .HasForeignKey(i => i.CashBoxId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.CustomerLesson)
            .WithMany(c => c.EducatorCosts)
            .HasForeignKey(i => i.SeanceId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.Company)
           .WithMany(c => c.EducatorCosts)
           .HasForeignKey(i => i.CompanyId)
           .OnDelete(DeleteBehavior.NoAction);
    }
}
