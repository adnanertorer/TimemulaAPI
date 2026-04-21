using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class AccountingTransaction : IAuditEntity
{
    public long Id { get; set; }
    public int AccountingTransactionTypeId { get; set; }
    public decimal Debt { get; set; }
    public decimal Claim { get; set; }
    public decimal Balance { get; set; }
    public string RelatingId { get; set; }
    public long? CustomerId { get; set; }
    public int? PersonType { get; set; }
    public DateTime? ProcessAt { get; set; }
    public long? SupplierId { get; set; }

    
    public Customer? Customer { get; set; }
    public AccountingTransactionType? AccountingTransactionType { get; set; }
    public Supplier? Supplier { get; set; }
    public StaffType? StaffType { get; set; }

    public ICollection<InstallmentMain> InstallmentMains { get; set; } = new HashSet<InstallmentMain>();
    public ICollection<Payment> Payments { get; set; } = new HashSet<Payment>();
}
