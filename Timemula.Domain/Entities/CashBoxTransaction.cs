using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class CashBoxTransaction : IAuditEntity
{
    public long Id { get; set; }
    public long CashBoxId { get; set; }
    public long? TransactionTypeId { get; set; }
    public decimal Cost { get; set; }
    public long? SeanceId { get; set; }

    public Company Company { get; set; }
    public CashBox CashBox { get; set; }
    public CashBoxTransactionType CashBoxTransactionType { get; set; }
    public CustomerLesson CustomerLesson { get; set; }
}
