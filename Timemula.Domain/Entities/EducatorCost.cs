using Timemula.Domain.Abstracts;
using Timemula.Domain.Enums;

namespace Timemula.Domain.Entities;

public class EducatorCost : IAuditEntity
{
    public long Id { get; set; }
    public long EducatorId { get; set; }
    public long PackageId { get; set; }
    public long LessonId { get; set; }
    public decimal Cost { get; set; }
    public string? Description { get; set; }
    public long TransactionTypeId { get; set; }
    public long? CashBoxId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? FinishDate { get; set; }
    public long SeanceId { get; set; }
    public EducatorCostApproveEnum ApproveType { get; set; }

    public Staff Staff { get; set; }
    public LessonPackage LessonPackage { get; set; }
    public Lesson Lesson { get; set; }
    public CashBox? CashBox { get; set; }
    public CustomerLesson CustomerLesson { get; set; }
    public Company Company { get; set; }
}
