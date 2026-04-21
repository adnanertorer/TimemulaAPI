using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class CustomerHealthConfiguration : IEntityTypeConfiguration<CustomerHealth>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<CustomerHealth> builder)
    {
        builder.HasKey(ch => ch.Id);
        builder.Property(ch => ch.CustomerId).IsRequired();
        builder.Property(ch => ch.Description).IsRequired().HasMaxLength(500);

        builder.HasOne(ch => ch.Customer)
            .WithMany(c => c.CustomerHealths)
            .HasForeignKey(ch => ch.CustomerId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(ch => ch.DiseaseMain)
            .WithMany(c => c.CustomerHealths)
            .HasForeignKey(ch => ch.MainDiseaseId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(ch => ch.DiseaseSub)
            .WithMany(c => c.CustomerHealths)
            .HasForeignKey(ch => ch.SubDiseaseId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(ch => ch.Company)
            .WithMany(c => c.CustomerHealths)
            .HasForeignKey(ch => ch.CompanyId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
