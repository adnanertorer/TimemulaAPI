using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class SubServiceClassroom : IAuditEntity
{
    public long Id { get; set; }
    public bool IsActive { get; set; }
    public long SubServiceId { get; set; }
    public long ClassroomId { get; set; }
    public int Priority { get; set; }

    public Company Company { get; set; }
    public SubService SubService { get; set; }
    public Classroom Classroom { get; set; }

}