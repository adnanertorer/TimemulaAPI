using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class AccountingTransactionType : IAuditEntity
{
    public int Id { get; set; }
    public string TransactionType { get; set; }

    public ICollection<AccountingTransaction> AccountingTransactions { get; set; } = new HashSet<AccountingTransaction>();
}
