using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class CashBox : IAuditEntity
{
    public long Id { get; set; }
    public string CashBoxName { get; set; }
    public int CashBoxType { get; set; }
    public string? Iban { get; set; }
    public string? BankAccountNumber { get; set; }

    public Company Company { get; set; }


    public ICollection<Payment> Payments { get; set; } = new HashSet<Payment>();
    public ICollection<DeptCollection> DeptCollections { get; set; } = new HashSet<DeptCollection>();
    public ICollection<CashBoxTransaction> CashBoxTransactions { get; set; } = new HashSet<CashBoxTransaction>();
    public ICollection<EducatorCost> EducatorCost { get; set; } = new HashSet<EducatorCost>();
}