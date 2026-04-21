using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class InstallmentSubConfiguration : IEntityTypeConfiguration<InstallmentSub>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<InstallmentSub> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.InstallmentMainId).IsRequired();
        builder.Property(x => x.PaymentAmount).IsRequired().HasColumnType("decimal(18,2)");
        builder.Property(x => x.PaymentAmount).IsRequired().HasColumnType("decimal(18,2)");
        builder.Property(x => x.PaymentDate).IsRequired();
        builder.Property(x => x.IsPayment).IsRequired().HasDefaultValue(false);
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();
        builder.Property(x => x.CompanyId).IsRequired();

        builder.HasOne(i => i.InstallmentMain)
          .WithMany(c => c.InstallmentSubs)
          .HasForeignKey(i => i.InstallmentMainId)
          .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.Company)
           .WithMany(c => c.InstallmentSubs)
           .HasForeignKey(i => i.CompanyId)
           .OnDelete(DeleteBehavior.NoAction);
    }
}
