using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class Payment : IAuditEntity
{
    public long Id { get; set; }
    public long? AccountingTransactionId { get; set; }
    public decimal PaymentAmount { get; set; }
    public long? CashBoxId { get; set; }
    public string? Description { get; set; }
    public long? SupplierId { get; set; }
    public long? AccountOwnerId { get; set; }

    public AccountingTransaction? AccountingTransaction { get; set; }
    public Company Company { get; set; }
    public CashBox? CashBox { get; set; }
    public Supplier? Supplier { get; set; }
}
