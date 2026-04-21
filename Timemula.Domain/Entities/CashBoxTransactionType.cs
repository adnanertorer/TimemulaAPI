using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class CashBoxTransactionType : IAuditEntity
{
    public CashBoxTransactionType()
    {
        CashBoxTransactions = new HashSet<CashBoxTransaction>();
    }

    public long Id { get; set; }
    public required string TransactionType { get; set; }

    public ICollection<CashBoxTransaction> CashBoxTransactions { get; set; }
}
