namespace Timemula.Application.Dtos;

public class InstallmentSubRequestModel
{
    public long Id { get; set; }
    public long InstallmentMainId { get; set; }
    public DateTime PaymentDate { get; set; }
    public decimal PaymentAmount { get; set; }
    public bool IsPayment { get; set; }
    public DateTime? PaymentAt { get; set; }
    public long CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}
