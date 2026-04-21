using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class ActualCustomerLesson : IAuditEntity
{
    public long Id { get; set; }
    public long? CustomerLessonDetailId { get; set; }
    public long CustomerId { get; set; }
    public long LessonPackageId { get; set; }
    public long ClassroomId { get; set; }
    public long EducatorId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime FinishDate { get; set; }
    public bool IsDone { get; set; }
    public string? UnicStrId { get; set; }
    public long LessonId { get; set; }
    public bool? IsMoved { get; set; }
    public bool? IsPayedToEducator { get; set; } = false;
    public bool? IsCancel { get; set; } = false;

    public Customer Customer { get; set; }
    public Staff Staff { get; set; }
    public Company Company { get; set; }
    public Lesson Lesson { get; set; }
    public CustomerLesson CustomerLesson { get; set; }
    public LessonPackage LessonPackage { get; set; }
    public Classroom Classroom { get; set; }


    public ICollection<EducatorLessonCost> EducatorLessonCosts { get; set; } = new HashSet<EducatorLessonCost>();
}
