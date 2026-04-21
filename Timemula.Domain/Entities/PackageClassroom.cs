using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class PackageClassroom : IAuditEntity
{
    public long Id { get; set; }
    public long ClassroomId { get; set; }
    public long LessonId { get; set; }
    public int MinCapacity { get; set; }
    public int MaxCapacity { get; set; }
    public int Priority { get; set; }

    public Classroom Classroom { get; set; }
    public Company Company { get; set; }
    public Lesson Lesson { get; set; }

}
