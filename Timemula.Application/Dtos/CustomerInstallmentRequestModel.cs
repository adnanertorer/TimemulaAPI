namespace Timemula.Application.Dtos;

public class CustomerInstallmentRequestModel
{
    public long Id { get; set; }
    public long CustomerId { get; set; }
    public int TotalInstallment { get; set; }
    public int DayNumber { get; set; }
    public decimal Interest { get; set; }
    public bool IsPackage { get; set; }
    public long ServiceId { get; set; }
    public decimal Amount { get; set; }
    public bool IsManuel { get; set; }
    public DateTime? PaymentDate { get; set; }
    public string RelatingId { get; set; } = string.Empty;
    public long CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}
