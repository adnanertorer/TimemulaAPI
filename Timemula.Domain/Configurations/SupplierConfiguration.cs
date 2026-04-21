using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class SupplierConfiguration : IEntityTypeConfiguration<Supplier>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.CompanyName).IsRequired().HasMaxLength(150);
        builder.Property(s => s.Authorized).IsRequired().HasMaxLength(50);
        builder.Property(s => s.Phone).IsRequired().HasMaxLength(20);
        builder.Property(s => s.Address).HasMaxLength(250);
        builder.Property(s => s.CreatedAt).IsRequired();
        builder.Property(s => s.CreatedBy).IsRequired();
        builder.Property(s => s.CompanyId).IsRequired();
        builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);

        builder.HasOne(s => s.Company)
            .WithMany(c => c.Suppliers)
            .HasForeignKey(s => s.CompanyId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(new Supplier
        {
            Id = 1,
            CompanyName = "ABC Supplies",
            Authorized = "John Doe",
            Phone = "123-456-7890",
            Address = "123 Main St, Anytown, USA",
            CompanyId = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            IsActive = true,
            IsDeleted = false
        });
    }
}
