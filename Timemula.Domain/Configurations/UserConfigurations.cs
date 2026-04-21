using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class UserConfigurations : IEntityTypeConfiguration<User>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Email).IsRequired().HasMaxLength(60);
        builder.Property(x => x.Password).IsRequired().HasMaxLength(70);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(50);
        builder.Property(x => x.Surname).IsRequired().HasMaxLength(50);
        builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.RefreshToken).HasMaxLength(250);
        builder.Property(x => x.Phone).IsRequired().HasMaxLength(20);
        builder.Property(x => x.SmsCode).HasMaxLength(4);
        builder.Property(x => x.EmailCode).HasMaxLength(150);
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();

        builder.HasMany(x => x.UserRoles)
            .WithOne(x => x.User)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Company)
            .WithMany(x => x.Users)
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.ToTable("Users");

        builder.HasData(new User
        {
            Id = 1,
            CompanyId = 1,
            Name = "Demo",
            Surname = "Demo",
            IsActive = true,
            Password = "97bcab716af0c5feaf8a13dfd1dad197",
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            Email = "demo@demo.com",
            IsDeleted = false,
            Phone = "5555555555"
        });
    }
}
