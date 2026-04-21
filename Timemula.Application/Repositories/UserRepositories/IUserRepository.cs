using Timemula.Application.Dtos;
using Timemula.Domain.Entities;

namespace Timemula.Application.Repositories.UserRepositories;

public interface IUserRepository
{
    void UpdateNonAysnc(UserResource resource);
    Task<User?> CheckUser(string email, string password, CancellationToken cancellationToken);
    Task<UserResource> GetUserWithRefreshToken(UserResource resource, CancellationToken cancellationToken);
    Task RemoveRefreshToken(UserResource resource, CancellationToken cancellationToken);
    Task<UserResource> AdminDetail(long id, CancellationToken cancellationToken);
    Task<StatusResource> UpdatePassword(UserPasswordResource userPasswordResource, long id, CancellationToken cancellationToken);
    Task<UserResource> UpdateInfo(UserResource resource, CancellationToken cancellationToken);
    Task<StatusResource> SendResetSmsCode(string email, CancellationToken cancellationToken);
    Task<StatusResource> ResetPassword(TemAdminInfo temAdminInfo, CancellationToken cancellationToken);
    Task<IEnumerable<SelectItemResource>> GetList(long companyId, CancellationToken cancellationToken);
    Task<UserResource> Register(RegisterCompanyModel model, CancellationToken cancellationToken);
    Task<bool> UpdateEmailCode(string email, string code, CancellationToken cancellationToken);
    Task<StatusResource> ResetPasswordWithEmail(ResetPasswordModel resetPassword, CancellationToken cancellationToken);
    Task<StatusResource> Logout(long id, CancellationToken cancellationToken);
    Task<StatusResource> CheckCompanyByEmail(RegisterCompanyModel registerCompanyModel, CancellationToken cancellationToken);
    Task<UserResource> Add(UserResource resource, CancellationToken cancellationToken);
    Task RemoveUser(long userId, long deletedBy, CancellationToken cancellationToken);
    void SetRefreshTokenNonAsync(UserResource resource);
    Task<CompanyUserResource> AddCompanyUser(CompanyUserResource resource, CancellationToken cancellationToken);
    Task<UserRole> AddUserRole(long userId, long roleId, CancellationToken cancellationToken);
    Task<RolePermission> AddPermissionToRole(long roleId, long permissionId, CancellationToken cancellationToken);
    Task<List<Permission>> PermissionsAsync(CancellationToken cancellationToken);
    Task<List<Permission>> UserPermissionsAsync(long userId, CancellationToken cancellationToken);
    Task<RolePermission> AddPermissionToRole(RolePermissionRequestDto resource, CancellationToken cancellationToken);
    Task<Role> AddRole(RoleAccessDto resource, CancellationToken cancellationToken);
    Task<List<Role>> GetRolesAsync(CancellationToken cancellationToken);
}
