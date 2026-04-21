using Timemula.Application.Dtos;
using Timemula.Application.Repositories.UserRepositories;
using Timemula.Application.Security;
using Timemula.Application.Security.UserSecurity;
using Timemula.Application.Services.Features.UserServices;
using Timemula.Domain.Messages;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.AdminUserServices;

public class UserAuthenticationService(IUserService userService, IUserTokenHandler adminTokenHandler) : IUserAuthenticationService
{
    public async Task<BaseResponse<AccessToken>> CreateAccessToken(UserResource userResource, CancellationToken cancellationToken)
    {
        var response = await userService.CheckUser(userResource.Email, userResource.Password, cancellationToken);
        if (response.Success)
        {
            if (response.DynamicClass != null)
            {
                var user = response.DynamicClass;
                if (user.RefreshTokenEndDate.HasValue)
                {
                    var nowTime = DateTime.UtcNow;
                    if (nowTime <= user.RefreshTokenEndDate.Value)
                    {
                        return new BaseResponse<AccessToken>()
                        {
                            ClientMessage = Messages.Successful,
                            DynamicClass = adminTokenHandler.ReturnAccessToken(user),
                            Message = Messages.Successful,
                            Success = true
                        };
                    }
                    else
                    {
                        var accessToken = adminTokenHandler.CreateAccessToken(user);
                        return new BaseResponse<AccessToken>()
                        {
                            ClientMessage = Messages.Successful,
                            DynamicClass = accessToken,
                            Message = Messages.Successful,
                            Success = true
                        };
                    }
                }
                else
                {
                    var accessToken = adminTokenHandler.CreateAccessToken(user);
                    return new BaseResponse<AccessToken>()
                    {
                        ClientMessage = Messages.Successful,
                        DynamicClass = accessToken,
                        Message = Messages.Successful,
                        Success = true
                    };
                }

            }
            else
            {
                return new BaseResponse<AccessToken>()
                {
                    ClientMessage = Messages.NoUser,
                    DynamicClass = null,
                    Message = Messages.NoUser,
                    Success = false
                };
            }

        }
        else
        {
            return new BaseResponse<AccessToken>()
            {
                ClientMessage = response.ClientMessage,
                DynamicClass = null,
                Message = response.Message,
                Success = false
            };
        }
    }

    public async Task<BaseResponse<AccessToken>> CreateAccessTokenByRefreshToken(UserResource adminUser, CancellationToken cancellationToken)
    {
        var response = await userService.GetUserWithRefreshToken(adminUser, cancellationToken);
        if (response.Success)
        {
            if(response.DynamicClass != null)
            {
                var admin = response.DynamicClass;
                if (admin.RefreshTokenEndDate.HasValue && admin.RefreshTokenEndDate.Value > DateTime.UtcNow)
                {
                    var accessToken = adminTokenHandler.CreateAccessToken(admin);
                    return new BaseResponse<AccessToken>(accessToken);
                }
                else
                {
                    return new BaseResponse<AccessToken>()
                    {
                        Message = Messages.RefreshTokenExpired,
                        ClientMessage = Messages.RefreshTokenExpired,
                        DynamicClass = null,
                        Success = false
                    };
                }
            }
            else
            {
                return new BaseResponse<AccessToken>()
                {
                    ClientMessage = response.ClientMessage,
                    DynamicClass = null,
                    Message = response.Message,
                    Success = false
                };
            }
            
        }
        else
        {
            return new BaseResponse<AccessToken>()
            {
                ClientMessage = response.ClientMessage,
                DynamicClass = null,
                Message = response.Message,
                Success = false
            };
        }
    }

    public async Task<BaseResponse<AccessToken>> RevokeRefreshToken(UserResource adminUser, CancellationToken cancellationToken)
    {
        var response = await userService.GetUserWithRefreshToken(adminUser, cancellationToken);
        if (response.Success)
        {
            await userService.RemoveRefreshToken(adminUser, cancellationToken);
            return new BaseResponse<AccessToken>(new AccessToken());
        }
        else
        {
            return new BaseResponse<AccessToken>()
            {
                ClientMessage = response.ClientMessage,
                DynamicClass = null,
                Message = response.Message,
                Success = false
            };
        }
    }
}
