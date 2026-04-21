using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;

namespace Timemula.Domain.Configurations;

public sealed class AccountingTransactionConfiguration : IEntityTypeConfiguration<AccountingTransaction>, ITimemulaEntityConfiguration
{
    public void Configure(EntityTypeBuilder<AccountingTransaction> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.AccountingTransactionTypeId).IsRequired();
        builder.Property(x => x.Debt).IsRequired().HasColumnType("decimal(18,2)");
        builder.Property(x => x.Claim).IsRequired().HasColumnType("decimal(18,2)");
        builder.Property(x => x.Balance).IsRequired().HasColumnType("decimal(18,2)");
        builder.Property(x => x.RelatingId).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();

        builder.HasOne(x => x.Customer)
            .WithMany(x => x.AccountingTransactions)
            .HasForeignKey(x => x.CustomerId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.StaffType)
           .WithMany(x => x.AccountingTransactions)
           .HasForeignKey(x => x.PersonType)
           .IsRequired(false)
           .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Supplier)
        .WithMany(x => x.AccountingTransactions)
        .HasForeignKey(x => x.SupplierId)
        .IsRequired(false)
        .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.AccountingTransactionType)
       .WithMany(x => x.AccountingTransactions)
       .HasForeignKey(x => x.AccountingTransactionTypeId)
       .IsRequired(false)
       .OnDelete(DeleteBehavior.NoAction);


        
    }
}
