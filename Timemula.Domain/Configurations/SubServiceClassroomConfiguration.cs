using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class SubServiceClassroomConfiguration : IEntityTypeConfiguration<SubServiceClassroom>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<SubServiceClassroom> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.SubServiceId).IsRequired();
        builder.Property(x => x.ClassroomId).IsRequired();
        builder.Property(x => x.Priority).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();
        builder.Property(x => x.CompanyId).IsRequired();

        builder.HasOne(i => i.Company)
          .WithMany(c => c.SubServiceClassrooms)
          .HasForeignKey(i => i.CompanyId)
          .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.Classroom)
         .WithMany(c => c.SubServiceClassrooms)
         .HasForeignKey(i => i.ClassroomId)
         .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.SubService)
         .WithMany(c => c.SubServiceClassrooms)
         .HasForeignKey(i => i.SubServiceId)
         .OnDelete(DeleteBehavior.NoAction);
    }
}
