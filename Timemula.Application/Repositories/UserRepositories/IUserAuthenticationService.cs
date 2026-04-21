using Timemula.Application.Dtos;
using Timemula.Application.Security.UserSecurity;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Repositories.UserRepositories
{
    public interface IUserAuthenticationService
    {
        Task<BaseResponse<AccessToken>> CreateAccessToken(UserResource resource, CancellationToken cancellationToken);
        Task<BaseResponse<AccessToken>> CreateAccessTokenByRefreshToken(UserResource resource, CancellationToken cancellationToken);
        Task<BaseResponse<AccessToken>> RevokeRefreshToken(UserResource resource, CancellationToken cancellationToken);
    }
}