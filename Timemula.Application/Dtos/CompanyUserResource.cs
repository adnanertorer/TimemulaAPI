namespace Timemula.Application.Dtos;

public class CompanyUserResource
{
    public long Id { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string? Name { get; set; }
    public string? Surname { get; set; }
    public bool IsActive { get; set; }
    public string PhoneNumber { get; set; }
    public List<RoleAccessDto> Roles { get; set; } = [];
}
