namespace Timemula.WebApi.Domain.Resources;

public class CustomerBalanceModel
{
    public string CurrentAccount { get; set; }
    public string? Name { get; set; }
    public decimal CurrentBalance { get; set; }
    public long CustomerId { get; set; }
    public decimal TotalDebt { get; set; }
    public decimal TotalClaim { get; set; }
    public decimal InstallmentDept { get; set; }
    public decimal CashDebt { get; set; }
    public string? Surname { get; set; }
    public long CreatedBy { get; set; }
    public long CompanyId { get; set; }
}
