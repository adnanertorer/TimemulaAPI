using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class DeptCollectionConfiguration : IEntityTypeConfiguration<DeptCollection>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<DeptCollection> builder)
    {
        builder.HasKey(dc => dc.Id);
        builder.Property(dc => dc.CollectionAmount).IsRequired().HasColumnType("decimal(18,2)");
        builder.Property(dc => dc.Description).HasMaxLength(250);
        builder.Property(dc => dc.CustomerId).IsRequired();

        builder.HasOne(dc => dc.Company)
            .WithMany(c => c.DeptCollections)
            .HasForeignKey(dc => dc.CompanyId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(dc => dc.Customer)
            .WithMany(c => c.DeptCollections)
            .HasForeignKey(dc => dc.CustomerId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(dc => dc.CashBox)
           .WithMany(c => c.DeptCollections)
           .HasForeignKey(dc => dc.CashBoxId)
           .IsRequired(false)
           .OnDelete(DeleteBehavior.NoAction);
    }
}
