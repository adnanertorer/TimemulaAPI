using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class AccountingTransactionTypeConfiguration : 
    IEntityTypeConfiguration<AccountingTransactionType>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<AccountingTransactionType> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TransactionType).IsRequired().HasMaxLength(50);
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();
        builder.Property(x => x.CompanyId).IsRequired();

        builder.HasMany(x => x.AccountingTransactions)
            .WithOne(x => x.AccountingTransactionType)
            .HasForeignKey(x => x.AccountingTransactionTypeId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(new AccountingTransactionType
        {
            Id = 1,
            TransactionType = "Paket Satış",
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            IsDeleted = false
        },
        new AccountingTransactionType
        {
            Id = 2,
            TransactionType = "Ürün Satış",
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            IsDeleted = false
        },
        new AccountingTransactionType
        {
            Id = 3,
            TransactionType = "Hakediş",
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            IsDeleted = false
        },
        new AccountingTransactionType
        {
            Id = 4,
            TransactionType = "Ürün Alış",
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            IsDeleted = false
        },
        new AccountingTransactionType
        {
            Id = 5,
            TransactionType = "Tahsilat",
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            IsDeleted = false
        },
        new AccountingTransactionType
        {
            Id = 6,
            TransactionType = "Ödeme",
            CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
            CreatedBy = 1,
            CompanyId = 1,
            IsDeleted = false
        },
         new AccountingTransactionType
         {
             Id = 7,
             TransactionType = "Taksit Tahsilat",
             CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
             CreatedBy = 1,
             CompanyId = 1,
             IsDeleted = false
         },
         new AccountingTransactionType
         {
             Id = 8,
             TransactionType = "Vadeli Satış",
             CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
             CreatedBy = 1,
             CompanyId = 1,
             IsDeleted = false
         },
          new AccountingTransactionType
          {
              Id = 9,
              TransactionType = "Taksitli Satış",
              CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
              CreatedBy = 1,
              CompanyId = 1,
              IsDeleted = false
          },
           new AccountingTransactionType
           {
               Id = 10,
               TransactionType = "Yapılandırma",
               CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
               CreatedBy = 1,
               CompanyId = 1,
               IsDeleted = false
           },
            new AccountingTransactionType
            {
                Id = 11,
                TransactionType = "Düzeltme",
                CreatedAt = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc),
                CreatedBy = 1,
                CompanyId = 1,
                IsDeleted = false
            });
    }
}
