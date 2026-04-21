namespace Timemula.Application.Dtos;

public class PaymentTypeModel
{
    public long Id { get; set; }
    public bool IsActive { get; set; }
    public string PaymentTypeName { get; set; } = string.Empty;
    public long CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}
