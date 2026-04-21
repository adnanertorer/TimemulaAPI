using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class PermissionConfiguration : IEntityTypeConfiguration<Permission>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.Property(x => x.CreatedBy).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CompanyId).IsRequired();

        builder.ToTable("Permissions");

        builder.HasData(new Permission
        {
            CreatedBy = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 1,
            IsDeleted = false,
            Name = "Categories",
            Code = "Categories",
            CompanyId = 1,
            Description = "Kategoriler."
        }, new Permission
        {
            CreatedBy = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 2,
            IsDeleted = false,
            Name = "SubCategories",
            Code = "SubCategories",
            CompanyId = 1,
            Description = "Alt kategoriler."
        },new Permission
        {
            CreatedBy = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 3,
            IsDeleted = false,
            Name = "Packages",
            Code = "Packages",
            CompanyId = 1,
            Description = "Paketler."
        }, new Permission
        {
            CreatedBy = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 4,
            IsDeleted = false,
            Name = "SearchEngines",
            Code = "SearchEngines",
            CompanyId = 1,
            Description = "Arama motorları."
        }, new Permission
        {
            CreatedBy = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 5,
            IsDeleted = false,
            Name = "StaffTypes",
            Code = "StaffTypes",
            CompanyId = 1,
            Description = "Personel Tipleri."
        }, new Permission
        {
            CreatedBy = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 6,
            IsDeleted = false,
            Name = "Branches",
            Code = "Branches",
            CompanyId = 1,
            Description = "Şubeler."
        }, new Permission
        {
            CreatedBy = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 7,
            IsDeleted = false,
            Name = "Lessons",
            Code = "Lessons",
            CompanyId = 1,
            Description = "Dersler."
        }, new Permission
        {
            CreatedBy = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 8,
            IsDeleted = false,
            Name = "Classrooms",
            Code = "Classrooms",
            CompanyId = 1,
            Description = "Sınıflar."
        }, new Permission
        {
            CreatedBy = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 9,
            IsDeleted = false,
            Name = "LessonClassrooms",
            Code = "LessonClassrooms",
            CompanyId = 1,
            Description = "Ders/Sınıf İlişkisi."
        }, new Permission
        {
            CreatedBy = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 10,
            IsDeleted = false,
            Name = "LessonStaffs",
            Code = "LessonStaffs",
            CompanyId = 1,
            Description = "Ders/Eğitmen İlişkisi."
        }, new Permission
        {
            CreatedBy = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 11,
            IsDeleted = false,
            Name = "FamilyMembers",
            Code = "FamilyMembers",
            CompanyId = 1,
            Description = "Ebeveyn Türleri."
        }, new Permission
        {
            CreatedBy = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 12,
            IsDeleted = false,
            Name = "Health",
            Code = "Health",
            CompanyId = 1,
            Description = "Sağlık Sorunları."
        }, new Permission
        {
            CreatedBy = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 13,
            IsDeleted = false,
            Name = "PackageModule",
            Code = "PackageModule",
            CompanyId = 1,
            Description = "Paket Kaydı."
        }, new Permission
        {
            CreatedBy = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 14,
            IsDeleted = false,
            Name = "Booking",
            Code = "Booking",
            CompanyId = 1,
            Description = "Randevu Girişi."
        }, new Permission
        {
            CreatedBy = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 15,
            IsDeleted = false,
            Name = "StaffLessonList",
            Code = "StaffLessonList",
            CompanyId = 1,
            Description = "Eğitmen Ders Listesi."
        }, new Permission
        {
            CreatedBy = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 16,
            IsDeleted = false,
            Name = "Staffs",
            Code = "Staffs",
            CompanyId = 1,
            Description = "Personel Tanımları."
        }, new Permission
        {
            CreatedBy = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 17,
            IsDeleted = false,
            Name = "Customers",
            Code = "Customers",
            CompanyId = 1,
            Description = "Müşteri Tanımları."
        }, new Permission
        {
            CreatedBy = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 18,
            IsDeleted = false,
            Name = "StaffPayments",
            Code = "StaffPayments",
            CompanyId = 1,
            Description = "Personel Hakedişleri."
        }, new Permission
        {
            CreatedBy = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 19,
            IsDeleted = false,
            Name = "StaffWorkDays",
            Code = "StaffWorkDays",
            CompanyId = 1,
            Description = "Personel Mesai Tanımları."
        }, new Permission
        {
            CreatedBy = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 20,
            IsDeleted = false,
            Name = "CashBox",
            Code = "CashBox",
            CompanyId = 1,
            Description = "Kasa Tanımları."
        }, new Permission
        {
            CreatedBy = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 21,
            IsDeleted = false,
            Name = "CashBoxTransactions",
            Code = "CashBoxTransactions",
            CompanyId = 1,
            Description = "Kasa Hareketleri."
        }, new Permission
        {
            CreatedBy = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 22,
            IsDeleted = false,
            Name = "AccountTransactions",
            Code = "AccountTransactions",
            CompanyId = 1,
            Description = "Hesap Hareketleri."
        }, new Permission
        {
            CreatedBy = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 23,
            IsDeleted = false,
            Name = "StaffPaymentTransactions",
            Code = "StaffPaymentTransactions",
            CompanyId = 1,
            Description = "Personel Hakediş Hareketleri."
        }, new Permission
        {
            CreatedBy = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 24,
            IsDeleted = false,
            Name = "CollectionTransactions",
            Code = "CollectionTransactions",
            CompanyId = 1,
            Description = "Tahsilat Hareketleri."
        }, new Permission
        {
            CreatedBy = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 25,
            IsDeleted = false,
            Name = "PaymentForm",
            Code = "PaymentForm",
            CompanyId = 1,
            Description = "Ödeme Formu."
        }, new Permission
        {
            CreatedBy = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 26,
            IsDeleted = false,
            Name = "Suppliers",
            Code = "Suppliers",
            CompanyId = 1,
            Description = "Tedarikçi Tanımları."
        }, new Permission
        {
            CreatedBy = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 27,
            IsDeleted = false,
            Name = "Products",
            Code = "Products",
            CompanyId = 1,
            Description = "Ürün Tanımları."
        }, new Permission
        {
            CreatedBy = 1,
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            Id = 28,
            IsDeleted = false,
            Name = "ProductTransactions",
            Code = "ProductTransactions",
            CompanyId = 1,
            Description = "Ürün Hareketleri."
        });
    }
}
