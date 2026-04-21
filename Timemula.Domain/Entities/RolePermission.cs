using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class RolePermission : IAuditEntity
{
    public long Id { get; set; }
    public long RoleId { get; set; }
    public long PermissionId { get; set; }

    public Role Role { get; set; }
    public Permission Permission { get; set; }
}
