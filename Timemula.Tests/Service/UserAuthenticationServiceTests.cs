using Timemula.Application.Dtos;
using Timemula.Application.Repositories.UserRepositories;
using Timemula.Application.Security.UserSecurity;
using Timemula.Application.Services.Features.UserServices;
using Timemula.Domain.Entities;
using Timemula.Domain.Messages;
using Timemula.Domain.Wrappers;
using Timemula.Service.Features.AdminUserServices;
using Xunit;

namespace Timemula.Tests.Service;

public sealed class UserAuthenticationServiceTests
{
    [Fact]
    public async Task CreateAccessToken_WithValidUser_ShouldReturnCreatedToken()
    {
        var expectedToken = new AccessToken
        {
            Token = "jwt-token",
            RefreshToken = "refresh-token",
            Expiration = DateTime.UtcNow.AddHours(1),
            FullName = "Demo User",
            UserId = 7,
            CompanyId = 11
        };

        var userService = new FakeUserService
        {
            CheckUserResponse = new BaseResponse<UserResource>
            {
                Success = true,
                ClientMessage = Messages.Successful,
                Message = Messages.Successful,
                DynamicClass = new UserResource
                {
                    Id = 7,
                    Email = "demo@example.com",
                    Password = string.Empty,
                    Name = "Demo",
                    Surname = "User",
                    CompanyId = 11,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = 1,
                    IsActive = true
                }
            }
        };
        var tokenHandler = new FakeUserTokenHandler { CreateAccessTokenResult = expectedToken };
        var service = new UserAuthenticationService(userService, tokenHandler);

        var result = await service.CreateAccessToken(new UserResource
        {
            Email = "demo@example.com",
            Password = "StrongPass1!"
        }, CancellationToken.None);

        Assert.True(result.Success);
        Assert.NotNull(result.DynamicClass);
        Assert.Equal(expectedToken.Token, result.DynamicClass!.Token);
        Assert.Equal("StrongPass1!", userService.LastCheckPassword);
        Assert.Equal(1, tokenHandler.CreateAccessTokenCallCount);
    }

    [Fact]
    public async Task CreateAccessToken_WhenUserNotFound_ShouldReturnNoUser()
    {
        var userService = new FakeUserService
        {
            CheckUserResponse = new BaseResponse<UserResource>
            {
                Success = false,
                ClientMessage = Messages.NoUser,
                Message = Messages.NoUser,
                DynamicClass = null
            }
        };
        var tokenHandler = new FakeUserTokenHandler();
        var service = new UserAuthenticationService(userService, tokenHandler);

        var result = await service.CreateAccessToken(new UserResource
        {
            Email = "missing@example.com",
            Password = "StrongPass1!"
        }, CancellationToken.None);

        Assert.False(result.Success);
        Assert.Equal(Messages.NoUser, result.ClientMessage);
        Assert.Null(result.DynamicClass);
        Assert.Equal(0, tokenHandler.CreateAccessTokenCallCount);
    }

    private sealed class FakeUserTokenHandler : IUserTokenHandler
    {
        public AccessToken CreateAccessTokenResult { get; set; } = new();
        public AccessToken ReturnAccessTokenResult { get; set; } = new();
        public int CreateAccessTokenCallCount { get; private set; }

        public AccessToken CreateAccessToken(UserResource resource)
        {
            CreateAccessTokenCallCount++;
            return CreateAccessTokenResult;
        }

        public AccessToken ReturnAccessToken(UserResource resource) => ReturnAccessTokenResult;

        public void RevokeRefreshToken(UserResource resource)
        {
        }
    }

    private sealed class FakeUserService : IUserService
    {
        public BaseResponse<UserResource> CheckUserResponse { get; set; } = new((UserResource?)null)
        {
            Success = false,
            ClientMessage = Messages.NoUser,
            Message = Messages.NoUser
        };

        public string? LastCheckPassword { get; private set; }

        public Task<BaseResponse<UserResource>> CheckUser(string email, string password, CancellationToken cancellationToken)
        {
            LastCheckPassword = password;
            return Task.FromResult(CheckUserResponse);
        }

        public Task<BaseResponse<UserResource>> GetUserWithRefreshToken(UserResource resource, CancellationToken cancellationToken)
            => throw new NotImplementedException();

        public Task<BaseResponse<UserResource>> RemoveRefreshToken(UserResource resource, CancellationToken cancellationToken)
            => throw new NotImplementedException();

        public Task<BaseResponse<UserResource>> AdminDetail(CancellationToken cancellationToken)
            => throw new NotImplementedException();

        public Task<BaseResponse<StatusResource>> UpdatePassword(UserPasswordResource userPasswordResource, CancellationToken cancellationToken)
            => throw new NotImplementedException();

        public Task<BaseResponse<UserResource>> UpdateInfo(UserResource resource, CancellationToken cancellationToken)
            => throw new NotImplementedException();

        public Task<BaseResponse<StatusResource>> SendResetSmsCode(string email, CancellationToken cancellationToken)
            => throw new NotImplementedException();

        public Task<BaseResponse<StatusResource>> ResetPassword(TemAdminInfo info, CancellationToken cancellationToken)
            => throw new NotImplementedException();

        public Task<BaseResponse<IEnumerable<SelectItemResource>>> GetList(CancellationToken cancellationToken)
            => throw new NotImplementedException();

        public Task<BaseResponse<UserResource>> Register(RegisterCompanyModel resource, CancellationToken cancellationToken)
            => throw new NotImplementedException();

        public Task<BaseResponse<StatusResource>> UpdateEmailCode(string email, string code, CancellationToken cancellationToken)
            => throw new NotImplementedException();

        public Task<BaseResponse<StatusResource>> ResetPasswordWitEmail(ResetPasswordModel resetPassword, CancellationToken cancellationToken)
            => throw new NotImplementedException();

        public Task<BaseResponse<StatusResource>> Logout(CancellationToken cancellationToken)
            => throw new NotImplementedException();

        public Task<BaseResponse<UserResource>> Add(UserResource resource, CancellationToken cancellationToken)
            => throw new NotImplementedException();

        public Task<BaseResponse<StatusResource>> RemoveUser(long userId, CancellationToken cancellationToken)
            => throw new NotImplementedException();

        public Task<BaseResponse<CompanyUserResource>> AddCompanyUser(CompanyUserResource resource, CancellationToken cancellationToken)
            => throw new NotImplementedException();

        public Task<BaseResponse<UserRoleRequestDto>> AddUserRole(UserRoleRequestDto resource, CancellationToken cancellationToken)
            => throw new NotImplementedException();

        public Task<BaseResponse<RolePermissionRequestDto>> AddPermissionToRole(RolePermissionRequestDto resource, CancellationToken cancellationToken)
            => throw new NotImplementedException();

        public Task<BaseResponse<List<Permission>>> PermissionsAsync(CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<BaseResponse<List<Permission>>> UserPermissionsAsync(long userId, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<BaseResponse<Role>> AddRole(RoleAccessDto resource, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<BaseResponse<List<Role>>> GetRolesAsync(CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
