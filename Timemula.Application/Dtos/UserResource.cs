namespace Timemula.Application.Dtos;

public class UserResource
{
    public long Id { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string? Name { get; set; }
    public string? Surname { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public long CreatedBy { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenEndDate { get; set; }
    public long CompanyId { get; set; }
    public List<RoleAccessDto> Roles { get; set; }
}
