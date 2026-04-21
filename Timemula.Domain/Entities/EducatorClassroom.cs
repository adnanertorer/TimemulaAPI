using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class EducatorClassroom : IAuditEntity
{
    public long Id { get; set; } 
    public long EducatorId { get; set; }
    public long? ClassroomId { get; set; }
    public int CurrentPersonCount { get; set; }
    public int ClassroomCapacity { get; set; }

    public Staff Staff { get; set; }
    public Classroom Classroom { get; set; }
    public Company Company { get; set; }
}
