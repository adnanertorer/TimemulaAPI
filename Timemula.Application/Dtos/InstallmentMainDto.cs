namespace Timemula.Application.Dtos;

public class InstallmentMainDto
{
    public long Id { get; set; }
    public long CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerSurname { get; set; } = string.Empty;

    public decimal PaymentAmount { get; set; }
    public decimal InterestAmount { get; set; }
    public decimal MainDept { get; set; }
    public decimal WithInterestAmount { get; set; }

    public int TotalInstallment { get; set; }
    public decimal InterestPercent { get; set; }
    public int DayNumber { get; set; }

    public long CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }

    public string CreatedByName { get; set; } = string.Empty;
}
