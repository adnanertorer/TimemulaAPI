using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class StaffType : IAuditEntity
{
    public int Id { get; set; }
    public bool IsActive { get; set; }
    public string StaffTypeName { get; set; }

    public Company Company { get; set; }

    public ICollection<Staff> Staffs { get; set; } = new HashSet<Staff>();
    public ICollection<AccountingTransaction> AccountingTransactions { get; set; } = new HashSet<AccountingTransaction>();
}