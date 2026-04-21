using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class Supplier: IAuditEntity, IBaseIdentityObject
{
    public long Id { get; set; }
    public required string CompanyName { get; set; }
    public required string Authorized { get; set; }
    public required string Phone { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; }
   

    public string GetFullName()
    {
        return CompanyName;
    }

    public Company Company { get; set; }
    public ICollection<AccountingTransaction> AccountingTransactions { get; set; } = new HashSet<AccountingTransaction>();
}
