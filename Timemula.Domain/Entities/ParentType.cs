using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class ParentType : IAuditEntity
{
    public long Id { get; set; }
    public required string ParentTypeName { get; set; }
    public bool IsActive { get; set; } = true;
    public Company Company { get; set; } 
    public ICollection<Customer> Customers { get; set; } = new HashSet<Customer>();
}