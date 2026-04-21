using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class SubServiceConfiguration : IEntityTypeConfiguration<SubService>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<SubService> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.MainServiceId).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();
        builder.Property(x => x.CompanyId).IsRequired();

        builder.HasOne(i => i.Company)
           .WithMany(c => c.SubServices)
           .HasForeignKey(i => i.CompanyId)
           .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.MainService)
           .WithMany(c => c.SubServices)
           .HasForeignKey(i => i.MainServiceId)
           .OnDelete(DeleteBehavior.NoAction);
    }
}
