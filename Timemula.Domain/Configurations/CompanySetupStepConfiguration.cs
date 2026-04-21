using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class CompanySetupStepConfiguration : IEntityTypeConfiguration<CompanySetupStep>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<CompanySetupStep> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();
        builder.Property(x => x.CompanyId).IsRequired();

        builder.HasOne(i => i.Company)
           .WithMany(c => c.CompanySetupSteps)
           .HasForeignKey(i => i.CompanyId)
           .OnDelete(DeleteBehavior.NoAction);
    }
}
