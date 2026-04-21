namespace Timemula.Application.Dtos;

public class CashBoxTransactionModel
{
    public long Id { get; set; }
    public long CashBoxId { get; set; }
    public required string CashBoxName { get; set; }
    public long TransactionTypeId { get; set; }
    public string? TransactionType { get; set; }
    public decimal Cost { get; set; }
    public DateTime CreatedAt { get; set; }
    public long? CreatedBy { get; set; }
}
