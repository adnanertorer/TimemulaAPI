using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class InstallmentMain : IAuditEntity
{
    public long Id { get; set; }
    public long CustomerId { get; set; }
    public decimal PaymentAmount { get; set; }
    public decimal InterestAmount { get; set; }
    public decimal MainDept { get; set; }
    public decimal WithInterestAmount { get; set; }
    public int TotalInstallment { get; set; }
    public decimal InterestPercent { get; set; }
    public int DayNumber { get; set; }
    public string RelatingId { get; set; }
    public long? AccountTransactionId { get; set; }

    public Customer Customer { get; set; }
    public Company Company { get; set; }

    public ICollection<InstallmentSub> InstallmentSubs { get; set; } = new HashSet<InstallmentSub>();
    public ICollection<AccountingTransaction> AccountingTransactions { get; set; } = new HashSet<AccountingTransaction>();
}
