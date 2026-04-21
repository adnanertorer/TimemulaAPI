using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class EducatorDaysHourConfiguration : IEntityTypeConfiguration<EducatorDaysHour>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<EducatorDaysHour> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(x => x.EducatorId).IsRequired();
        builder.Property(x => x.Day).IsRequired();
        builder.Property(x => x.StartTime).IsRequired();
        builder.Property(x => x.FinishTime).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();
        builder.Property(x => x.CompanyId).IsRequired();

        builder.HasOne(i => i.Company)
           .WithMany(c => c.EducatorDaysHours)
           .HasForeignKey(i => i.CompanyId)
           .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(i => i.Staff)
         .WithMany(c => c.EducatorDaysHours)
         .HasForeignKey(i => i.EducatorId)
         .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(new EducatorDaysHour
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            Day = 1,
            EducatorId = 1,
            StartTime = new TimeSpan(8, 30, 0),
            FinishTime = new TimeSpan(17, 30, 0),
            Id = 1,
            IsDeleted = false
        }, new EducatorDaysHour
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            Day = 2,
            EducatorId = 1,
            StartTime = new TimeSpan(8, 30, 0),
            FinishTime = new TimeSpan(17, 30, 0),
            Id = 2,
            IsDeleted = false
        }, new EducatorDaysHour
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            Day = 3,
            EducatorId = 1,
            StartTime = new TimeSpan(8, 30, 0),
            FinishTime = new TimeSpan(17, 30, 0),
            Id = 3,
            IsDeleted = false
        }, new EducatorDaysHour
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            Day = 4,
            EducatorId = 1,
            StartTime = new TimeSpan(8, 30, 0),
            FinishTime = new TimeSpan(17, 30, 0),
            Id = 4,
            IsDeleted = false
        }, new EducatorDaysHour
        {
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            Day = 5,
            EducatorId = 1,
            StartTime = new TimeSpan(8, 30, 0),
            FinishTime = new TimeSpan(17, 30, 0),
            Id = 5,
            IsDeleted = false
        });
    }
}
