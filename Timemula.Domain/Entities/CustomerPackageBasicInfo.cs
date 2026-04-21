using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class CustomerPackageBasicInfo : IAuditEntity
{
    [Column("Id"), Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }
    public long CustomerId { get; set; }

    public long? LessonPackageId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime FinishDate { get; set; }
    public long? ClassroomId { get; set; }
    public long? StaffId { get; set; }


    [ForeignKey(nameof(CustomerId))]
    public Customer Customer { get; set; }

    [ForeignKey(nameof(LessonPackageId))]
    public LessonPackage LessonPackage { get; set; }

    [ForeignKey(nameof(ClassroomId))]
    public Classroom Classroom { get; set; }

    [ForeignKey(nameof(StaffId))]
    public Staff Staff { get; set; }

    [ForeignKey(nameof(CompanyId))] 
    public Company Company { get; set; }
}
