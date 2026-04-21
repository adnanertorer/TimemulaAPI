using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class AdminUser : IAuditEntity
{
    [Column("Id"), Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }
    [MaxLength(60)]
    public required string Email { get; set; }
    public required string Password { get; set; }
    [MaxLength(50)]
    public required string Name { get; set; }
    [MaxLength(50)]
    public required string Surname { get; set; }
    public bool IsActive { get; set; } = true;
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenEndDate { get; set; }
    [MaxLength(20)]
    public required string Phone { get; set; }
    [MaxLength(4)]
    public string? SmsCode { get; set; }
    [MaxLength(150)]
    public string? EmailCode { get; set; }

    [ForeignKey(nameof(CompanyId))]
    public Company? Company { get; set; }
}
