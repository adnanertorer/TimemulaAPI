using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class CustomerLesson : IAuditEntity
{
    public long Id { get; set; }
    public long CustomerId { get; set; }
    public long LessonPackageId { get; set; }
    public long ClassroomId { get; set; }
    public long EducatorId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime FinishDate { get; set; }
    public bool IsDone { get; set; }
    public string? UnicStrId { get; set; }
    public long LessonId { get; set; }
    public bool? IsPayedToEducator { get; set; } = false;

    public Customer Customer { get; set; }
    public Classroom Classroom { get; set; }
    public Staff Staff { get; set; }
    public Company Company { get; set; }
    public Lesson Lesson { get; set; }
    public LessonPackage LessonPackage { get; set; }


    public ICollection<ActualCustomerLesson> ActualCustomerLessons { get; set; } = new HashSet<ActualCustomerLesson>(); 
    public ICollection<CashBoxTransaction> CashBoxTransactions { get; set; } = new HashSet<CashBoxTransaction>();
    public ICollection<EducatorCost> EducatorCosts { get; set; } = new HashSet<EducatorCost>();

}
