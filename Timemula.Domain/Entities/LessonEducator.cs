using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class LessonEducator : IAuditEntity
{
    public long Id { get; set; }
    public long StaffId { get; set; }
    public bool IsActive { get; set; } 
    public long LessonId { get; set; }
    public decimal SeansPrice { get; set; }

    public Company Company { get; set; }
    public Staff Staff { get; set; }
    public Lesson Lesson { get; set; }

}
