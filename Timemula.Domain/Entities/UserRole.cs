using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class UserRole : IAuditEntity
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public long RoleId { get; set; }
    public User User { get; set; }
    public Role Role { get; set; }
}
