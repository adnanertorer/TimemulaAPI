using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class ParticipantTypeConfiguration : IEntityTypeConfiguration<ParticipantType>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<ParticipantType> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ParticipantTypeName).IsRequired().HasMaxLength(50);
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();

        builder.HasOne(i => i.Company)
            .WithMany(c => c.ParticipantTypes)
            .HasForeignKey(i => i.CompanyId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(new ParticipantType
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            ParticipantTypeName = "Yetişkin",
            IsDeleted = false,
            Id = 1
        }, new ParticipantType
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            ParticipantTypeName = "Çocuk",
            IsDeleted = false,
            Id = 2
        }, new ParticipantType
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            ParticipantTypeName = "Kriter Yok",
            IsDeleted = false,
            Id = 3
        });
    }
}
