namespace Timemula.Application.Dtos;

public class AccountingTransactionTempRequestModel
{
    public long Id { get; set; }
    public int TransactionType { get; set; }
    public decimal Debt { get; set; }
    public decimal Claim { get; set; }
    public decimal Balance { get; set; }
    public string? RelatingId { get; set; }
    public string? UnicKey { get; set; }
    public int? PersonType { get; set; }
    public long CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}
