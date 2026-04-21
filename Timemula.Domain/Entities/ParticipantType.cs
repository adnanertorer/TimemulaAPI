using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class ParticipantType : IAuditEntity
{
    public long Id { get; set; }
    public string ParticipantTypeName { get; set; }

    public Company Company { get; set; }
    public ICollection<LessonPackage> LessonPackages { get; set; }
}
