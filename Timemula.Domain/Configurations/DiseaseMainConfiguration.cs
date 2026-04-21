using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class DiseaseMainConfiguration : IEntityTypeConfiguration<DiseaseMain>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<DiseaseMain> builder)
    {
        builder.HasKey(dm => dm.Id);
        builder.Property(dm => dm.DiseaseCategoryName).IsRequired().HasMaxLength(150);
        builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);

        builder.HasOne(i => i.Company)
           .WithMany(c => c.DiseaseMains)
           .HasForeignKey(i => i.CompanyId)
           .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.DiseaseSubs)
            .WithOne(s => s.DiseaseMain)
            .HasForeignKey(s => s.DiseaseMainId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.CustomerHealths)
            .WithOne(s => s.DiseaseMain)
            .HasForeignKey(s => s.MainDiseaseId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
