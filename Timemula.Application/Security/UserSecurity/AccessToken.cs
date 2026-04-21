using Timemula.Application.Dtos;

namespace Timemula.Application.Security.UserSecurity;

public class AccessToken
{
    public string Token { get; set; }
    public DateTime Expiration { get; set; }
    public string? RefreshToken { get; set; }
    public string FullName { get; set; }
    public long UserId { get; set; }
    public long CompanyId { get; set; }
    public List<RoleAccessDto> Roles { get; set; } = new List<RoleAccessDto>();
}
