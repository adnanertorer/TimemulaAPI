namespace Timemula.Application.Dtos;

public class AccountingTransactionRequestModel
{
    public long Id { get; set; }
    public int AccountingTransactionTypeId { get; set; }
    public decimal Debt { get; set; }
    public decimal Claim { get; set; }
    public decimal Balance { get; set; }
    public string? RelatingId { get; set; }
    public long? CustomerId { get; set; }
    public int? PersonType { get; set; }
    public DateTime? ProcessAt { get; set; }
    public long? SupplierId { get; set; }
    public long CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}
