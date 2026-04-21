using Timemula.Application.Dtos;
using Timemula.Domain.Entities;
using Timemula.Domain.Wrappers;

namespace Timemula.Application.Services.Features.UserServices;

public interface IUserService
{
    Task<BaseResponse<UserResource>> CheckUser(string email, string password, CancellationToken cancellationToken);
    Task<BaseResponse<UserResource>> GetUserWithRefreshToken(UserResource resource, CancellationToken cancellationToken);
    Task<BaseResponse<UserResource>> RemoveRefreshToken(UserResource resource, CancellationToken cancellationToken);
    Task<BaseResponse<UserResource>> AdminDetail(CancellationToken cancellationToken);
    Task<BaseResponse<StatusResource>> UpdatePassword(UserPasswordResource userPasswordResource, CancellationToken cancellationToken);
    Task<BaseResponse<UserResource>> UpdateInfo(UserResource resource, CancellationToken cancellationToken);
    Task<BaseResponse<StatusResource>> SendResetSmsCode(string email, CancellationToken cancellationToken);
    Task<BaseResponse<StatusResource>> ResetPassword(TemAdminInfo temAdminInfo, CancellationToken cancellationToken);
    Task<BaseResponse<IEnumerable<SelectItemResource>>> GetList(CancellationToken cancellationToken);
    Task<BaseResponse<UserResource>> Register(RegisterCompanyModel resource, CancellationToken cancellationToken);
    Task<BaseResponse<StatusResource>> UpdateEmailCode(string email, string code, CancellationToken cancellationToken);
    Task<BaseResponse<StatusResource>> ResetPasswordWitEmail(ResetPasswordModel resetPassword, CancellationToken cancellationToken);
    Task<BaseResponse<StatusResource>> Logout(CancellationToken cancellationToken);
    Task<BaseResponse<UserResource>> Add(UserResource resource,  CancellationToken cancellationToken);
    Task<BaseResponse<StatusResource>> RemoveUser(long userId, CancellationToken cancellationToken);
    Task<BaseResponse<CompanyUserResource>> AddCompanyUser(CompanyUserResource resource, CancellationToken cancellationToken);
    Task<BaseResponse<UserRoleRequestDto>> AddUserRole(UserRoleRequestDto resource, CancellationToken cancellationToken);
    Task<BaseResponse<RolePermissionRequestDto>> AddPermissionToRole(RolePermissionRequestDto resource, CancellationToken cancellationToken);
    Task<BaseResponse<List<Permission>>> PermissionsAsync(CancellationToken cancellationToken);
    Task<BaseResponse<List<Permission>>> UserPermissionsAsync(long userId, CancellationToken cancellationToken);
    Task<BaseResponse<Role>> AddRole(RoleAccessDto resource, CancellationToken cancellationToken);
    Task<BaseResponse<List<Role>>> GetRolesAsync(CancellationToken cancellationToken);
}