namespace Timemula.Application.Dtos;

public class PaymentModel
{
    public long Id { get; set; }
    public long? AccountingTransactionId { get; set; }
    public decimal PaymentAmount { get; set; }
    public long CashBoxId { get; set; }
    public string Description { get; set; } = null!;
    public long SupplierId { get; set; }
}
