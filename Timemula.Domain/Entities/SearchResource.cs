using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class SearchResource : IAuditEntity
{
    public long Id { get; set; }
    public string SearchResourceName { get; set; }
   
    public Company Company { get; set; }
    public ICollection<Customer> Customers { get; set; }
}