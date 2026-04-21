namespace Timemula.Application.Dtos;

public class GeneralCustomerBalanceDto
{
    public long CustomerId { get; set; }
    public string CurrentAccount { get; set; } = string.Empty;
    public decimal CurrentBalance { get; set; }
    public decimal TotalDebt { get; set; }
    public decimal TotalClaim { get; set; }
    public decimal InstallmentDebt { get; set; }
    public decimal CashDebt { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public long CreatedBy { get; set; }
}

