namespace Timemula.Application.Dtos;

public class RoleAccessDto
{
    public int Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }

    public List<PermissionAccessDto> Permissions { get; set; } = new List<PermissionAccessDto>();
}
