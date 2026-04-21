using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class SearchResourceConfiguration : IEntityTypeConfiguration<SearchResource>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<SearchResource> builder)
    {
        builder.HasKey(i => i.Id);
        builder.Property(x => x.SearchResourceName).IsRequired().HasMaxLength(50);
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();
        builder.Property(x => x.CompanyId).IsRequired();
        builder.Property(i => i.SearchResourceName)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasOne(i => i.Company)
            .WithMany(i => i.SearchResources)
            .HasForeignKey(i => i.CompanyId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(i => i.Customers)
            .WithOne(i => i.SearchResource)
            .HasForeignKey(i => i.SearchResourceId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(new SearchResource
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            SearchResourceName = "Google",
            IsDeleted = false,
            Id = 1
        }, new SearchResource
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            SearchResourceName = "Facebook",
            IsDeleted = false,
            Id = 2
        }, new SearchResource
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            SearchResourceName = "İnstagram",
            IsDeleted = false,
            Id = 3
        }, new SearchResource
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            SearchResourceName = "Youtube",
            IsDeleted = false,
            Id = 4
        });
    }
}
