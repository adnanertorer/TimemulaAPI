using System.ComponentModel.DataAnnotations.Schema;
using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class EducatorLessonCost : IAuditEntity
{
    public long Id { get; set; }
    public long StaffId { get; set; }
    public long? ActualCustomerLessonId { get; set; }
    public decimal Cost { get; set; }
    public string? Description { get; set; }

    public Staff Staff { get; set; }
    public ActualCustomerLesson? ActualCustomerLesson { get; set; }
    [ForeignKey(nameof(CompanyId))]
    public Company Company { get; set; }
}
