using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.UserRepositories;
using Timemula.Application.Security;
using Timemula.Domain;
using Timemula.Domain.Entities;

namespace Timemula.Persistence.Repositories.UserRepositories;

public class UserRepository(TimemulaDbContext context, IUnitOfWork unitOfWork) : BaseRepository(context, unitOfWork), IUserRepository
{
    public void UpdateNonAysnc(UserResource resource)
    {
        var user = _context.Users.Find(resource.Id);
        if (user is null)
            throw new ArgumentNullException("User not found");

        user.Email = resource.Email;
        user.IsActive = resource.IsActive;
        user.Name = resource.Name;
        user.Surname = resource.Surname;
        user.Password = resource.Password;
        user.RefreshToken = resource.RefreshToken;
        user.RefreshTokenEndDate = resource.RefreshTokenEndDate;
        _unitOfWork.Complate();
    }

    public void SetRefreshTokenNonAsync(UserResource resource)
    {
        var user = _context.Users.Find(resource.Id);
        if (user is null)
            throw new ArgumentNullException("User not found");
        user.RefreshToken = resource.RefreshToken;
        user.RefreshTokenEndDate = resource.RefreshTokenEndDate;
        _unitOfWork.Complate();
    }

    public async Task<User?> CheckUser(string email, string password, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .Include(i => i.UserRoles)
                .ThenInclude(i => i.Role)
            .Include(i => i.UserRoles)
                .ThenInclude(i => i.Role)
                .ThenInclude(i => i.RolePermissions)
                .ThenInclude(i => i.Permission)
            .FirstOrDefaultAsync(i => i.Email.Equals(email), cancellationToken);

        if (user is null)
            return null;

        var verificationResult = Encryptor.VerifyPassword(password, user.Password);
        if (verificationResult == PasswordVerificationResult.Failed)
            return null;

        if (verificationResult == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.Password = Encryptor.HashPassword(password);
            await _unitOfWork.ComplateAsync(cancellationToken);
        }

        return user;
    }

    public async Task<UserResource> GetUserWithRefreshToken(UserResource resource, CancellationToken cancellationToken)
    {
        var user = await _context.Users.AsNoTracking()
            .FirstOrDefaultAsync(i => i.RefreshToken.Equals(resource.RefreshToken), cancellationToken);
        return user.Adapt<UserResource>();
    }

    public async Task RemoveRefreshToken(UserResource resource, CancellationToken cancellationToken)
    {
        var member = await _context.Users.AsNoTracking().FirstOrDefaultAsync(i => i.Id == resource.Id, cancellationToken);
        member.RefreshToken = null;
        await _unitOfWork.ComplateAsync(cancellationToken);
    }

    public async Task<UserResource> AdminDetail(long id, CancellationToken cancellationToken)
    {
        var user = await _context.AdminUsers.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
        if (user is null)
            throw new ArgumentNullException("User not found");

        var resource = new UserResource
        {
            Id = user.Id,
            Email = user.Email,
            Name = user.Name,
            Surname = user.Surname,
            Password = string.Empty,
            CompanyId = user.CompanyId,
            IsActive = user.IsActive
        };
        return resource;
    }

    public async Task<StatusResource> CheckCompanyByEmail(RegisterCompanyModel registerCompanyModel, CancellationToken cancellationToken)
    {
        var company = await _context.Companies.AsNoTracking()
            .AnyAsync(i => i.CompanyPhone.Equals(registerCompanyModel.CompanyPhone)
            || i.CompanyName.Equals(registerCompanyModel.CompanyName), cancellationToken);

        if (company)
            return new StatusResource() { Status = false, StatusInt = 0 };

        var user = await _context.Users.AsNoTracking()
            .AnyAsync(i => i.Email.Equals(registerCompanyModel.Email), cancellationToken);

        return user ? new StatusResource() { Status = false, StatusInt = 0 } : new StatusResource() { Status = true, StatusInt = 1 };
    }

    public async Task<UserResource> Add(UserResource resource, CancellationToken cancellationToken)
    {
        var hashedPassword = Encryptor.HashPassword(resource.Password);

        await _context.AddAsync(new User
        {
            Name = resource.Name,
            Password = hashedPassword,
            Email = resource.Email,
            Phone = resource.Password,
            Surname = resource.Surname,
            CompanyId = resource.CompanyId,
            CreatedBy = resource.CreatedBy,
            CreatedAt = resource.CreatedAt,
            IsActive = resource.IsActive,
            IsDeleted = false
        }, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<CompanyUserResource> AddCompanyUser(CompanyUserResource resource, CancellationToken cancellationToken)
    {
        var hashedPassword = Encryptor.HashPassword(resource.Password);

        await _context.AddAsync(new User
        {
            Name = resource.Name,
            Password = hashedPassword,
            Email = resource.Email,
            Phone = resource.PhoneNumber,
            Surname = resource.Surname,
            IsActive = resource.IsActive,
        }, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public async Task<UserRole> AddUserRole(long userId, long roleId, CancellationToken cancellationToken)
    {
        var userRole = new UserRole
        {
            UserId = userId,
            RoleId = roleId
        };
        await _context.UserRoles.AddAsync(userRole, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return userRole;
    }

    public async Task<RolePermission> AddPermissionToRole(long roleId, long permissionId, CancellationToken cancellationToken)
    {
        var rolePermission = new RolePermission
        {
           PermissionId = permissionId,
           RoleId = roleId
        };
        await _context.RolePermissions.AddAsync(rolePermission, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return rolePermission;
    }

    public async Task RemoveUser(long userId, long deletedBy, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FirstOrDefaultAsync(i => i.Id == userId, cancellationToken);
        if (user is null)
            throw new ArgumentNullException("User not found");

        user.DeletedAt = DateTime.UtcNow;
        user.DeletedBy = deletedBy;
        user.IsActive = false;
        user.IsDeleted = true;

        await _unitOfWork.ComplateAsync(cancellationToken);
    }

    public async Task<IEnumerable<SelectItemResource>> GetList(long companyId, CancellationToken cancellationToken)
    {
        List<SelectItemResource> selectItemResources = new();
        var list = await _context.Users.Where(i => i.IsActive == true && i.CompanyId == companyId).ToListAsync(cancellationToken);
        foreach (var item in list)
        {
            SelectItemResource resource = new()
            {
                Text = item.Name + ' ' + item.Surname,
                Value = item.Id
            };
            selectItemResources.Add(resource);
        }
        return selectItemResources;
    }

    public async Task<StatusResource> UpdatePassword(UserPasswordResource userPasswordResource, long id, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
        if (user is null)
            throw new ArgumentNullException("User not found");

        if (userPasswordResource.NewPassword != userPasswordResource.PasswordAgain)
        {
            return new StatusResource() { Status = false, StatusInt = -2 };
        }

        var verificationResult = Encryptor.VerifyPassword(userPasswordResource.OldPassword, user.Password);
        if (verificationResult is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded)
        {
            var newPass = Encryptor.HashPassword(userPasswordResource.NewPassword);
            user.Password = newPass;
            await _unitOfWork.ComplateAsync(cancellationToken);
            return new StatusResource() { Status = true, StatusInt = 1 };
        }
        else
        {
            return new StatusResource() { Status = false, StatusInt = -1 };
        }
    }

    public async Task<UserResource> UpdateInfo(UserResource resource, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FirstOrDefaultAsync(i => i.Id == resource.Id, cancellationToken);
        if (user is null)
            throw new ArgumentNullException("User not found");

        user.Email = resource.Email;
        user.Name = resource.Name;
        user.Surname = resource.Surname;

        await _unitOfWork.ComplateAsync(cancellationToken);
        return resource;
    }

    public Task<StatusResource> SendResetSmsCode(string email, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public async Task<StatusResource> ResetPassword(TemAdminInfo temAdminInfo, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FirstOrDefaultAsync(i => i.SmsCode.Equals(temAdminInfo.SmsCode.Trim()), cancellationToken);
        if (user is null)
            throw new ArgumentNullException("User not found");

        user.SmsCode = null;
        user.Password = Encryptor.HashPassword(temAdminInfo.Password);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return new StatusResource() { Status = true, StatusInt = 1 };

    }

    public async Task<StatusResource> ResetPasswordWithEmail(ResetPasswordModel resetPassword, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FirstOrDefaultAsync(i => i.EmailCode.Equals(resetPassword.Code.Trim()), cancellationToken);

        if (user is null)
            throw new ArgumentNullException("User not found");

        user.EmailCode = null;
        user.Password = Encryptor.HashPassword(resetPassword.Password);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return new StatusResource() { Status = true, StatusInt = 1 };
    }

    public async Task<UserResource> Register(RegisterCompanyModel model, CancellationToken cancellationToken)
    {
        var company = new Company
        {
            CompanyAddress = model.CompanyAddress,
            CompanyName = model.CompanyName,
            IsActive = true,
            CompanyPhone = model.CompanyPhone,
            CityId = model.CityId,
            DistrictId = model.DistrictId
        };

        await _context.Companies.AddAsync(company, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);

        var password = Encryptor.HashPassword(model.Password);

        var user = new User
        {
            CompanyId = company.Id,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = company.Id,
            Email = model.Email,
            IsActive = true,
            Name = model.Name,
            Surname = model.Surname,
            Password = password,
            Phone = model.CompanyPhone
        };

        await _context.Users.AddAsync(user, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);

        var resource = new UserResource
        {
            CompanyId = user.CompanyId,
            CreatedAt = user.CreatedAt,
            CreatedBy = user.CompanyId,
            Email = user.Email,
            IsActive = user.IsActive,
            Name = user.Name,
            Surname = user.Surname,
            Password = model.Password
        };

        return resource;
    }

    public async Task<bool> UpdateEmailCode(string email, string code, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FirstOrDefaultAsync(i => i.Email.Equals(email), cancellationToken);
        if (user is null)
            throw new ArgumentNullException("User not found");

        user.EmailCode = code;
        _context.Users.Update(user);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return true;
    }

    public async Task<StatusResource> Logout(long id, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
        if (user is null)
            throw new ArgumentNullException("User not found");

        user.RefreshToken = null;
        user.RefreshTokenEndDate = null;
        _context.Users.Update(user);
        await _unitOfWork.ComplateAsync(cancellationToken);

        return new StatusResource() { Status = true, StatusInt = 1 };
    }

    public async Task<List<Permission>> UserPermissionsAsync(long userId, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .Include(i => i.UserRoles)
                .ThenInclude(i => i.Role)
                .ThenInclude(i => i.RolePermissions)
                .ThenInclude(i => i.Permission)
            .FirstOrDefaultAsync(i => i.Id == userId, cancellationToken);
        if (user is null)
            throw new ArgumentNullException("User not found");
        var permissions = user.UserRoles
            .SelectMany(i => i.Role.RolePermissions)
            .Select(i => i.Permission)
            .Distinct()
            .ToList();
        return permissions;
    }

    public async Task<List<Permission>> PermissionsAsync(CancellationToken cancellationToken)
    {
        var permissions = await _context.Permissions
            .AsNoTracking()
            .OrderBy(i => i.Name)
            .ToListAsync(cancellationToken);
        return permissions;
    }

    public async Task<Role> AddRole(RoleAccessDto resource, CancellationToken cancellationToken)
    {
        var role = new Role
        {
            Name = resource.Name,
            Code = resource.Code
        };
        await _context.Roles.AddAsync(role, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return role;
    }

    public async Task<RolePermission> AddPermissionToRole(RolePermissionRequestDto resource, CancellationToken cancellationToken)
    {
        var role = await _context.Roles.FirstOrDefaultAsync(i => i.Id == resource.RoleId, cancellationToken);
        if (role is null)
            throw new ArgumentNullException("Role not found");

        var permission = await _context.Permissions.FirstOrDefaultAsync(i => i.Id == resource.PermissionId, cancellationToken);
        if (permission is null)
            throw new ArgumentNullException("Permission not found");

        var rolePermission = new RolePermission
        {
            RoleId = resource.RoleId,
            PermissionId = resource.PermissionId
        };
        await _context.RolePermissions.AddAsync(rolePermission, cancellationToken);
        await _unitOfWork.ComplateAsync(cancellationToken);
        return rolePermission;
    }

    public async Task<List<Role>> GetRolesAsync(CancellationToken cancellationToken)
    {
        return await _context.Roles
            .AsNoTracking()
            .Include(i => i.RolePermissions)
                .ThenInclude(i => i.Permission)
            .OrderBy(i => i.Name)
            .ToListAsync(cancellationToken);
    }
}
