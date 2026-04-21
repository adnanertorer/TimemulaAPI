using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Timemula.Domain.Abstracts;


namespace Timemula.Domain.Entities;

public class CustomerPackageBasicInfoTemp : IAuditEntity
{
    [Column("Id"), Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }
    public long? ArtPackageId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime FinishDate { get; set; }
    public long? ClassroomId { get; set; }
    public long? StaffId { get; set; }
    [MaxLength(50)]
    public required string UnicKey { get; set; }

    [ForeignKey(nameof(ArtPackageId))]
    public LessonPackage? ArtPackage { get; set; }

    [ForeignKey(nameof(ClassroomId))]
    public Classroom? Classroom { get; set; }

    [ForeignKey(nameof(StaffId))]
    public Staff? Staff { get; set; }

    [ForeignKey(nameof(CompanyId))]
    public Company Company { get; set; }
}
