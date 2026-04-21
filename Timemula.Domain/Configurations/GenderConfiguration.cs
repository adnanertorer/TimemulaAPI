using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class GenderConfiguration : IEntityTypeConfiguration<Gender>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<Gender> builder)
    {
        builder.HasKey(g => g.Id);
        builder.Property(g => g.GenderName)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasData(new Gender
        {
            GenderName = "Erkek",
            Id = 1
        }, new Gender
        {
            GenderName = "Kadın",
            Id = 2
        });
    }
}
