using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class MainService : IAuditEntity
{
    public long Id { get; set; }
    public string ServiceName { get; set; }
    public bool IsActive { get; set; }

    public Company Company { get; set; }
    public ICollection<SubService> SubServices { get; set; } = new HashSet<SubService>();
}