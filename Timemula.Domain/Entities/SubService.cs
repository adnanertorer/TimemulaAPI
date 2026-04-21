using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class SubService : IAuditEntity
{
    public long Id { get; set; }
    public bool IsActive { get; set; }
    public long MainServiceId { get; set; }

    public Company Company { get; set; }
    public MainService MainService { get; set; }
    public ICollection<SubServiceClassroom> SubServiceClassrooms { get; set; } = new HashSet<SubServiceClassroom>();
}
