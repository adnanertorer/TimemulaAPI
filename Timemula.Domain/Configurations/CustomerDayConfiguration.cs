using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class CustomerDayConfiguration : IEntityTypeConfiguration<CustomerDay>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<CustomerDay> builder)
    {
        builder.HasKey(cd => cd.Id);
        builder.Property(cd => cd.BasicInfoId).IsRequired();
        builder.Property(cd => cd.CustomerId).IsRequired();
        builder.Property(cd => cd.DaysArray).HasMaxLength(50);
        builder.Property(cd => cd.UniqKey).HasMaxLength(50);

        builder.HasOne(cd => cd.Customer)
            .WithMany(c => c.CustomerDays)
            .HasForeignKey(cd => cd.CustomerId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
