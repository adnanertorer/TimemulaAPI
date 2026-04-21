using Timemula.Domain.Abstracts;

namespace Timemula.Domain.Entities;

public class Permission : IAuditEntity
{
    public long Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }

    public ICollection<RolePermission> RolePermissions { get; set; } = new HashSet<RolePermission>();
}
