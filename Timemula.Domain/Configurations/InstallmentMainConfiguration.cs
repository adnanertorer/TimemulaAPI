using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class InstallmentMainConfiguration : IEntityTypeConfiguration<InstallmentMain>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<InstallmentMain> builder)
    {

        builder.HasKey(x => x.Id);
        builder.Property(x => x.CustomerId).IsRequired();
        builder.Property(x => x.PaymentAmount).IsRequired().HasColumnType("decimal(18,2)");
        builder.Property(x => x.InterestAmount).IsRequired().HasColumnType("decimal(18,2)");
        builder.Property(x => x.MainDept).IsRequired().HasColumnType("decimal(18,2)");
        builder.Property(x => x.WithInterestAmount).IsRequired().HasColumnType("decimal(18,2)");
        builder.Property(x => x.TotalInstallment).IsRequired();
        builder.Property(x => x.InterestPercent).IsRequired().HasColumnType("decimal(18,2)");
        builder.Property(x => x.DayNumber).IsRequired();
        builder.Property(x => x.RelatingId).IsRequired().HasMaxLength(50);
        builder.Property(x => x.AccountTransactionId).IsRequired(false);
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();
        builder.Property(x => x.CompanyId).IsRequired();

        builder.HasOne(i => i.Customer)
            .WithMany(c => c.InstallmentMains)
            .HasForeignKey(i => i.CustomerId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.Company)
            .WithMany(c => c.InstallmentMains)
            .HasForeignKey(i => i.CompanyId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.InstallmentSubs)
          .WithOne(s => s.InstallmentMain)
          .HasForeignKey(s => s.InstallmentMainId)
          .OnDelete(DeleteBehavior.NoAction);
    }
}
