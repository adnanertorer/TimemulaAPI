namespace Timemula.Application.Dtos;

public class InstallmentSubDto
{
    public long Id { get; set; }
    public long InstallmentMainId { get; set; }
    public DateTime PaymentDate { get; set; }
    public decimal PaymentAmount { get; set; }
    public bool IsPayment { get; set; }
    public DateTime? PaymentAt { get; set; }

    public long CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;

    public long CreatedBy { get; set; }
}
