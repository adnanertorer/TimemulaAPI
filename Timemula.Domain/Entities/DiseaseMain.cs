using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class DiseaseMain : IAuditEntity
{
    public long Id { get; set; }
    public string DiseaseCategoryName { get; set; }
    public bool IsActive { get; set; }

    public Company Company { get; set; }

    public ICollection<DiseaseSub> DiseaseSubs { get; set; } = new HashSet<DiseaseSub>();
    public ICollection<CustomerHealth> CustomerHealths { get; set; } = new HashSet<CustomerHealth>();
}
