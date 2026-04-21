using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class DeptCollection : IAuditEntity
{
    public long Id { get; set; }
    public decimal CollectionAmount { get; set; }
    public long? CashBoxId { get; set; }
    public string? Description { get; set; }
    public long CustomerId { get; set; }

    public Customer Customer { get; set; }
    public CashBox? CashBox { get; set; }
    public Company Company { get; set; }

}
