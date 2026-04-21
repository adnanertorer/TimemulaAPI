using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class MeetingRequest : IAuditEntity
{
    [Column("Id"), Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }
    [MaxLength(50)]
    public required string RequestByName { get; set; }
    public DateTime MeetingDate { get; set; }
    [MaxLength(50)]
    public required string Title { get; set; }
    [MaxLength(250)]
    public string? RequestDescription { get; set; }
    public bool IsDone { get; set; } = false;
    public long RelationStaff { get; set; }

    [ForeignKey(nameof(RelationStaff))]
    public Staff? Staff { get; set; }

    [ForeignKey(nameof(CompanyId))]
    public Company Company { get; set; }

}
