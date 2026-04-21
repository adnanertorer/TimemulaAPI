using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;
using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class CustomerLessonsTemp : IAuditEntity
{
    [Column("Id"), Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }
    public long LessonPackageId { get; set; }
    public long ClassroomId { get; set; }
    public long EducatorId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime FinishDate { get; set; }
    public bool IsDone { get; set; } = false;
    public string? UnicStrId { get; set; }
    public long LessonId { get; set; }
    public bool? IsPayedToEducator { get; set; } = false;
    [MaxLength(50)]
    public string? UnicKey { get; set; }

    [ForeignKey(nameof(LessonPackageId))]
    public LessonPackage LessonPackage { get; set; }

    [ForeignKey(nameof(ClassroomId))]
    public Classroom Classroom { get; set; }

    [ForeignKey(nameof(EducatorId))]
    public Staff Staff { get; set; }

    [ForeignKey(nameof(CompanyId))]
    public Company Company { get; set; }

    [ForeignKey(nameof(LessonId))]
    public Lesson Lesson { get; set; }
}
