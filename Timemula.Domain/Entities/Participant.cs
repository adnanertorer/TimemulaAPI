using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class Participant : IAuditEntity
{
    public long Id { get; set; }
    public string ParticipantName { get; set; }
    public bool IsActive { get; set; } 

    public Company Company { get; set; }
    public ICollection<LessonPackage> LessonPackages { get; set; } = new HashSet<LessonPackage>();
}
