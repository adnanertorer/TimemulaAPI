using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class EducatorClassroomConfiguration : IEntityTypeConfiguration<EducatorClassroom>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<EducatorClassroom> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.EducatorId).IsRequired();
        builder.Property(x => x.CurrentPersonCount).IsRequired().HasDefaultValue(0);
        builder.Property(x => x.ClassroomCapacity).IsRequired();

        builder.HasOne(i => i.Company)
            .WithMany(c => c.EducatorClassrooms)
            .HasForeignKey(i => i.CompanyId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.Staff)
            .WithMany(c => c.EducatorClassrooms)
            .HasForeignKey(i => i.EducatorId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.Classroom)
            .WithMany(c => c.EducatorClassrooms)
            .HasForeignKey(i => i.ClassroomId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
