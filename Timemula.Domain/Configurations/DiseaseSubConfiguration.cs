using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class DiseaseSubConfiguration : IEntityTypeConfiguration<DiseaseSub>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<DiseaseSub> builder)
    {
        builder.HasKey(ds => ds.Id);
        builder.Property(ds => ds.DiseaseName).IsRequired().HasMaxLength(150);
        builder.Property(ds => ds.Description).IsRequired();
        builder.Property(ds => ds.DiseaseMainId).IsRequired();
        builder.Property(ds => ds.IsRequiredDescription).IsRequired().HasDefaultValue(false);
        builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);

        builder.HasOne(ds => ds.DiseaseMain)
            .WithMany(dm => dm.DiseaseSubs)
            .HasForeignKey(ds => ds.DiseaseMainId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(ds => ds.Company)
            .WithMany(c => c.DiseaseSubs)
            .HasForeignKey(ds => ds.CompanyId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.CustomerHealths)
            .WithOne(s => s.DiseaseSub)
            .HasForeignKey(s => s.SubDiseaseId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
