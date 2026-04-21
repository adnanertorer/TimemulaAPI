using Timemula.Application.Dtos;

namespace Timemula.Application.Security.UserSecurity;

public interface IUserTokenHandler
{
    AccessToken CreateAccessToken(UserResource resource);
    AccessToken ReturnAccessToken(UserResource resource);
    void RevokeRefreshToken(UserResource resource);
}
