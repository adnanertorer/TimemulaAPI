using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class User : IAuditEntity
{
    public long Id { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public bool IsActive { get; set; } 
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenEndDate { get; set; }
    public string Phone { get; set; }
    public string? SmsCode { get; set; }
    public string? EmailCode { get; set; }
    public Company? Company { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = new HashSet<UserRole>();
}