using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading;
using System.Threading.Tasks;
using Timemula.Application.Dtos;
using Timemula.Application.Services.Features.UserServices;
using Timemula.WebApi.Tools;

namespace Timemula.WebApi.Controllers
{
    public class UserController(IUserService userService, Application.Repositories.UserRepositories.IUserAuthenticationService userAuthenticationService, IValidator<RegisterCompanyModel> validator,
        IValidator<LoginResource> loginValidator, IValidator<ForgotPasswordModel> forgotPasswordValidator,
        IValidator<ResetPasswordModel> resetPasswordValidator, MailService mailSenderService, IConfiguration configuration) : ApiControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Login(LoginResource resource, CancellationToken cancellationToken)
        {
            var validationResult = await loginValidator.ValidateAsync(resource, cancellationToken);

            if (!validationResult.IsValid)
            {
                return FromValidation(validationResult);
            }

            UserResource user = new() { Email = resource.Email, Password = resource.Password, Name = "", Surname = "" };
            var response = await userAuthenticationService.CreateAccessToken(user, cancellationToken);
            return FromClientMessageResponse(response);
        }

        [HttpPost]
        public async Task<IActionResult> Add(UserResource resource, CancellationToken cancellationToken)
        {
            var response = await userService.Add(resource, cancellationToken);
            return FromClientMessageResponse(response);
        }

        [HttpPost]
        public async Task<IActionResult> AddCompanyUser(CompanyUserResource resource, CancellationToken cancellationToken)
        {
            var response = await userService.AddCompanyUser(resource, cancellationToken);
            return FromClientMessageResponse(response);
        }

        [HttpPost]
        public async Task<IActionResult> AddUserRole(UserRoleRequestDto resource, CancellationToken cancellationToken)
        {
            var response = await userService.AddUserRole(resource, cancellationToken);
            return FromClientMessageResponse(response);
        }

        [HttpPost]
        public async Task<IActionResult> AddPermissionToRole(RolePermissionRequestDto resource, CancellationToken cancellationToken)
        {
            var response = await userService.AddPermissionToRole(resource, cancellationToken);
            return FromClientMessageResponse(response);
        }

        [HttpPost]
        public async Task<IActionResult> RefreshToken(UserResource resource, CancellationToken cancellationToken)
        {
            var response = await userAuthenticationService.CreateAccessTokenByRefreshToken(resource, cancellationToken);
            return FromClientMessageResponse(response);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> RevokeRefreshToken(UserResource resource, CancellationToken cancellationToken)
        {
            var response = await userAuthenticationService.RevokeRefreshToken(resource, cancellationToken);
            return FromClientMessageResponse(response);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Detail(CancellationToken cancellationToken)
        {
            var response = await userService.AdminDetail(cancellationToken);
            return FromClientMessageResponse(response);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> UpdatePassword(UserPasswordResource userPasswordResource, CancellationToken cancellationToken)
        {
            var response = await userService.UpdatePassword(userPasswordResource, cancellationToken);
            return FromClientMessageResponse(response);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> UpdateInfo(UserResource resource, CancellationToken cancellationToken)
        {
            var response = await userService.UpdateInfo(resource, cancellationToken);
            return FromClientMessageResponse(response);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Logout(CancellationToken cancellationToken)
        {
            var response = await userService.Logout(cancellationToken);
            return FromClientMessageResponse(response);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> PermissionList(CancellationToken cancellationToken)
        {
            var response = await userService.PermissionsAsync(cancellationToken);
            return FromClientMessageResponse(response);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> UserPermissionList([FromQuery] long userId, CancellationToken cancellationToken)
        {
            var response = await userService.UserPermissionsAsync(userId, cancellationToken);
            return FromClientMessageResponse(response);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> RemoveUser([FromQuery] long userId, CancellationToken cancellationToken)
        {
            var response = await userService.RemoveUser(userId, cancellationToken);
            return FromClientMessageResponse(response);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddRole(RoleAccessDto role, CancellationToken cancellationToken)
        {
            var response = await userService.AddRole(role, cancellationToken);
            return FromClientMessageResponse(response);
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> SendResetEmail(ForgotPasswordModel forgotPasswordModel, CancellationToken cancellationToken)
        {
            var validationResult = await forgotPasswordValidator.ValidateAsync(forgotPasswordModel, cancellationToken);

            if (!validationResult.IsValid)
            {
                return FromValidation(validationResult);
            }

            var tokenKey = Guid.NewGuid();
            var updateResult = await userService.UpdateEmailCode(forgotPasswordModel.Email, tokenKey.ToString(), cancellationToken);
            if (!updateResult.Success)
            {
                return Ok(CreatePasswordResetResponse());
            }

            var resetPasswordBaseUrl = configuration["Security:PasswordResetBaseUrl"];
            if (!Uri.TryCreate(resetPasswordBaseUrl, UriKind.Absolute, out var resetPasswordUri))
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "Parola sifirlama baglantisi yapilandirmasi gecersiz."
                });
            }

            if (!Uri.UriSchemeHttps.Equals(resetPasswordUri.Scheme, StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(resetPasswordUri.Host, "localhost", StringComparison.OrdinalIgnoreCase))
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "Parola sifirlama baglantisi guvenli bir URL olmali."
                });
            }

            var resetLink = new Uri(resetPasswordUri, tokenKey.ToString()).ToString();

            var result = await mailSenderService.SendPasswordResetEmailAsync(forgotPasswordModel.Email, resetLink);

            return FromClientMessageResponse(result);
        }

        [HttpPost]
        [AllowAnonymous]
        [Obsolete]
        public async Task<IActionResult> ResetPassword(TemAdminInfo temAdminInfo, CancellationToken cancellationToken)
        {
            _ = temAdminInfo;
            _ = cancellationToken;
            await Task.CompletedTask;

            return StatusCode(StatusCodes.Status410Gone, new
            {
                message = "Bu parola sifirlama yontemi guvenlik nedeniyle devre disi birakildi. E-posta tabanli akis kullanin."
            });
        }

        [HttpPost]
        [AllowAnonymous]
        [Obsolete]
        public async Task<IActionResult> ResetPasswordWithEmail(ResetPasswordModel resetPasswordModel, CancellationToken cancellationToken)
        {
            var validationResult = await resetPasswordValidator.ValidateAsync(resetPasswordModel, cancellationToken);

            if (!validationResult.IsValid)
            {
                return FromValidation(validationResult);
            }

            var response = await userService.ResetPasswordWitEmail(resetPasswordModel, cancellationToken);
            return FromClientMessageResponse(response);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> List(CancellationToken cancellationToken)
        {
            var response = await userService.GetList(cancellationToken);
            return FromClientMessageResponse(response);
        }


        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Roles(CancellationToken cancellationToken)
        {
            var response = await userService.GetRolesAsync(cancellationToken);
            return FromClientMessageResponse(response);
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterCompanyModel resource, CancellationToken cancellationToken)
        {
            ValidationResult validationResult = await validator.ValidateAsync(resource, cancellationToken);

            if (!validationResult.IsValid)
            {
                return FromValidation(validationResult);
            }
            var response = await userService.Register(resource, cancellationToken);
            if (response.Success && response.DynamicClass != null)
            {
                var tokenResponse = await userAuthenticationService.CreateAccessToken(response.DynamicClass, cancellationToken);
                return FromClientMessageResponse(tokenResponse);
            }
            else
            {
                return BadRequest(response);
            }
        }

        private static object CreatePasswordResetResponse() => new
        {
            success = true,
            message = "Eger e-posta adresi sistemde kayitliysa, parola sifirlama baglantisi gonderilecektir."
        };
    }
}
