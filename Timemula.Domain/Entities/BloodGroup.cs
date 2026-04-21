using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class BloodGroup : IAuditEntity
{
    public int Id { get; set; }
    public string BloodGroupName { get; set; }

    public Company Company { get; set; }
    public ICollection<Customer> Customers { get; set; } = new List<Customer>();
}