namespace Timemula.Application.Dtos;

public class PaymentFilter
{
    public long CashBoxId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public long CompanyId { get; set; }
}
