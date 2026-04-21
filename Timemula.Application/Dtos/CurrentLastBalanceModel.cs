using Timemula.Domain.Enums;

namespace Timemula.Application.Dtos;

public class CurrentLastBalanceModel
{
    public decimal Dept { get; set; }
    public decimal Claim { get; set; }
    public decimal Balance { get; set; }
    public long CustomerId { get; set; }
    public TransactionTypeEnum TransactionType { get; set; }
    public string? Name { get; set; }
    public string? Surname { get; set; }
    public long Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public decimal TotalInstallmentDebt { get; set; }
    public long CreatedBy { get; set;  }
    public required string TransactionTypeName { get; set; }
    public PersonTypeEnum PersonType { get; set; }
    public InstallmentMainDto? InstallmentMainDto { get; set; }
}
