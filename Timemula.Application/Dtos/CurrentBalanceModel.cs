namespace Timemula.WebApi.Domain.Resources;

public class CurrentBalanceModel
{
    public string CurrentAccount { get; set; }
    public decimal CurrentBalance { get; set; }
    public long CustomerId { get; set; }
    public decimal WithInterestAmount { get; set; }
    public decimal MainDept { get; set; }
    public long InstallmentId { get; set; }
    public string RelatingId { get; set; }
    public decimal TotalPayment { get; set; }
    public int TransactionType { get; set; }
    public decimal TotalInstallmentDebt { get; set; }
    public long CreatedBy { get; set; }
}
