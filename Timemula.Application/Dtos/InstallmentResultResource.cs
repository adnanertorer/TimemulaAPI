using Timemula.Domain.Entities;

namespace Timemula.Application.Dtos;

public class InstallmentResultResource
{
    public List<DateTime> PaymentDates { get; set; }
    public decimal PaymentAmount { get; set; }
    public decimal InterestAmount { get; set; }
    public decimal MainDept { get; set; }
    public decimal WithInterestAmount { get; set; }
    public int TotalInstallment { get; set; }
    public decimal InterestPercent { get; set; }
    public int DayNumber { get; set; }
    public long CustomerId { get; set; }
    public long CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public long MainId { get; set; }
    public DateTime? PaymentDate { get; set; }
    public string RelatingId { get; set; }
    public int TransactionId { get; set; }
    public List<AccountingTransaction> transactions;
}
