namespace Timemula.Application.Dtos;

public class AccountingTransactionModel
{
    public long Id { get; set; }
    public int TransactionType { get; set; }
    public decimal Debt { get; set; }
    public decimal Claim { get; set; }
    public decimal Balance { get; set; }
    public string? RelatingId { get; set; }
    public DateTime CreatedAt { get; set; }
    public long CreatedBy { get; set; }
    public long? CustomerId { get; set; }
    public required string TransactionTypeName { get; set; }
    public required string CurrentAccount { get; set; }
    public int? PersonType { get; set; }
    public DateTime? ProcessAt { get; set; }
    public long? WarehouseTransactionId { get; set; }
    public long? SupplierId { get; set; }
    public long CompanyId { get; set; }
}
