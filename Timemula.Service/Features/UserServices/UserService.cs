using Microsoft.Extensions.Logging;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.UserRepositories;
using Timemula.Application.Services.Features.UserServices;
using Timemula.Domain.Abstracts;
using Timemula.Domain.Entities;
using Timemula.Domain.Messages;
using Timemula.Domain.Wrappers;

namespace Timemula.Service.Features.UserServices;

public class UserService(
    IUserRepository userRepository,
    ICurrentUser currentUser,
    ILogger<UserService> logger)
    : BaseService(logger, currentUser), IUserService
{
    public async Task<BaseResponse<UserResource>> CheckUser(string email, string password, CancellationToken cancellationToken)
    {
        try
        {
            var user = await userRepository.CheckUser(email, password, cancellationToken);
            if (user is null)
            {
                return new BaseResponse<UserResource>
                {
                    Success = false,
                    Message = Messages.DataNotFound,
                    ClientMessage = Messages.DataNotFound,
                    DynamicClass = null
                };
            }

            var resourceResult = new UserResource
            {
                Id = user.Id,
                Name = user.Name,
                Surname = user.Surname,
                Email = user.Email,
                CompanyId = user.CompanyId,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                CreatedBy = user.CreatedBy,
                RefreshToken = user.RefreshToken,
                RefreshTokenEndDate = user.RefreshTokenEndDate,
                Roles = user.UserRoles.Count != 0 ? [.. user.UserRoles.Select(i => new RoleAccessDto
                {
                    Code = i.Role.Code,
                    Name = i.Role.Name,
                    Permissions = [.. i.Role.RolePermissions.Select(j => new PermissionAccessDto
                    {
                        Code = j.Permission.Code,
                        Name = j.Permission.Name
                    })]
                })] : new List<RoleAccessDto>()
            };

            return new BaseResponse<UserResource>
            {
                Success = true,
                Message = Messages.Successful,
                ClientMessage = Messages.Successful,
                DynamicClass = resourceResult
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);

            return new BaseResponse<UserResource>
            {
                Success = false,
                Message = ex.Message,
                ClientMessage = Messages.ErrorMessage,
                DynamicClass = null
            };
        }
    }

    public Task<BaseResponse<UserResource>> GetUserWithRefreshToken(UserResource resource, CancellationToken cancellationToken)
        => Execute(() => userRepository.GetUserWithRefreshToken(resource, cancellationToken));

    public Task<BaseResponse<UserResource>> RemoveRefreshToken(UserResource resource, CancellationToken cancellationToken)
        => Execute(async () =>
        {
            await userRepository.RemoveRefreshToken(resource, cancellationToken);
            return new UserResource
            {
                Name = string.Empty,
                Password = string.Empty,
                Email = string.Empty,
                Surname = string.Empty,
                CompanyId = 0,
                Id = 0,
                IsActive = true
            };
        });

    public Task<BaseResponse<UserResource>> AdminDetail(CancellationToken cancellationToken)
        => Execute(() => userRepository.AdminDetail(UserId, cancellationToken));

    public Task<BaseResponse<UserResource>> UpdateInfo(UserResource resource, CancellationToken cancellationToken)
        => Execute(() =>
        {
            resource.Id = UserId;
            return userRepository.UpdateInfo(resource, cancellationToken);
        });

    public Task<BaseResponse<StatusResource>> ResetPassword(TemAdminInfo info, CancellationToken cancellationToken)
        => Execute(() => userRepository.ResetPassword(info, cancellationToken));

    public Task<BaseResponse<IEnumerable<SelectItemResource>>> GetList(CancellationToken cancellationToken)
        => Execute(() => userRepository.GetList(CompanyId, cancellationToken));

    public async Task<BaseResponse<UserResource>> Register(RegisterCompanyModel resource, CancellationToken cancellationToken)
    {
        var status = await userRepository.CheckCompanyByEmail(resource, cancellationToken);

        if (!status.Status)
        {
            return new BaseResponse<UserResource>
            {
                Success = false,
                Message = Messages.RegisterInformationExist,
                ClientMessage = Messages.RegisterInformationExist,
                DynamicClass = null
            };
        }

        return new BaseResponse<UserResource>
        {
            Success = true,
            Message = Messages.Successful,
            ClientMessage = Messages.Successful,
            DynamicClass = await userRepository.Register(resource, cancellationToken)
        };
    }

    public Task<BaseResponse<StatusResource>> UpdateEmailCode(string email, string code, CancellationToken cancellationToken)
        => Execute(async () =>
        {
            var result = await userRepository.UpdateEmailCode(email, code, cancellationToken);

            if (!result)
            {
                return new StatusResource
                {
                    Status = false,
                    StatusInt = 0
                };
            }

            return new StatusResource
            {
                Status = true,
                StatusInt = 1
            };
        });

    public Task<BaseResponse<StatusResource>> ResetPasswordWitEmail(ResetPasswordModel resetPassword, CancellationToken cancellationToken)
        => Execute(() => userRepository.ResetPasswordWithEmail(resetPassword, cancellationToken));

    public Task<BaseResponse<StatusResource>> Logout(CancellationToken cancellationToken)
        => Execute(async () =>
        {
            var result = await userRepository.Logout(UserId, cancellationToken);
            return result;
        });

    public Task<BaseResponse<UserResource>> Add(UserResource resource, CancellationToken cancellationToken) =>
        Execute(async () => await userRepository.Add(resource, cancellationToken));

    public Task<BaseResponse<CompanyUserResource>> AddCompanyUser(CompanyUserResource resource, CancellationToken cancellationToken) =>
       Execute(async () => await userRepository.AddCompanyUser(resource, cancellationToken));

    public Task<BaseResponse<UserRoleRequestDto>> AddUserRole(UserRoleRequestDto resource, CancellationToken cancellationToken) =>
       Execute(async () => {
           var userRole = await userRepository.AddUserRole(resource.UserId, resource.RoleId, cancellationToken);
           return new UserRoleRequestDto
           {
               UserId = userRole.UserId,
               RoleId = userRole.RoleId
           };
       });

    public Task<BaseResponse<RolePermissionRequestDto>> AddPermissionToRole(RolePermissionRequestDto resource, CancellationToken cancellationToken) =>
      Execute(async () => {
          var rolePermission = await userRepository.AddPermissionToRole(resource.RoleId, resource.PermissionId, cancellationToken);
          return new RolePermissionRequestDto
          {
              PermissionId = rolePermission.PermissionId,
              RoleId = rolePermission.RoleId
          };
      });

    public Task<BaseResponse<StatusResource>> RemoveUser(long userId, CancellationToken cancellationToken)
        => Execute<StatusResource>(async () =>
        {
             await userRepository.RemoveUser(userId, UserId, cancellationToken);
             return new StatusResource
             {
                 Status = true,
                 StatusInt = 1
             };
        });

    public Task<BaseResponse<StatusResource>> UpdatePassword(UserPasswordResource userPasswordResource, CancellationToken cancellationToken)
        => Execute(() => userRepository.UpdatePassword(userPasswordResource, UserId, cancellationToken));

    public Task<BaseResponse<StatusResource>> SendResetSmsCode(string email, CancellationToken cancellationToken)
        => Execute<StatusResource>(() => throw new NotImplementedException());

    public Task<BaseResponse<List<Permission>>> PermissionsAsync(CancellationToken cancellationToken)
        => Execute(() => userRepository.PermissionsAsync(cancellationToken));

    public Task<BaseResponse<List<Permission>>> UserPermissionsAsync(long userId, CancellationToken cancellationToken)
        => Execute(() => userRepository.UserPermissionsAsync(userId, cancellationToken));

    public Task<BaseResponse<Role>> AddRole(RoleAccessDto resource, CancellationToken cancellationToken) =>
        Execute(async () => await userRepository.AddRole(resource, cancellationToken));

    public Task<BaseResponse<List<Role>>> GetRolesAsync(CancellationToken cancellationToken) =>
       Execute(async () => await userRepository.GetRolesAsync(cancellationToken));
}
