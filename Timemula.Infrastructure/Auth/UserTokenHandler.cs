using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Timemula.Application.Dtos;
using Timemula.Application.Repositories.UserRepositories;
using Timemula.Application.Security.UserSecurity;
using Timemula.Domain;

namespace Timemula.Infrastructure.Auth;

public class UserTokenHandler(
    IOptions<UserTokenOptions> tokenOptions,
    IUnitOfWork unitOfWork,
    IUserRepository userRepository)
    : IUserTokenHandler
{
    private readonly UserTokenOptions _tokenOptions = tokenOptions.Value;

    public AccessToken CreateAccessToken(UserResource resource)
    {
        var accessTokenExpiration = DateTime.UtcNow.AddMinutes(_tokenOptions.AccessTokenExpiration);
        var securityKey = SignHandler.GetSecurityKey(_tokenOptions.SecurityKey);
        var signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256Signature);
        var jwtSecurityToken = new JwtSecurityToken(
            issuer: _tokenOptions.Issuer, audience: _tokenOptions.Audience, expires: accessTokenExpiration,
            notBefore: DateTime.UtcNow, signingCredentials: signingCredentials, claims: GetClaims(resource));
        var handler = new JwtSecurityTokenHandler();
        var token = handler.WriteToken(jwtSecurityToken);
        var accessToken = new AccessToken
        {
            Token = token,
            RefreshToken = CreateRefreshToken(),
            Expiration = accessTokenExpiration,
            FullName = resource.Name + " " + resource.Surname,
            UserId = resource.Id,
            CompanyId = resource.CompanyId,
            Roles = resource.Roles
        };
        resource.RefreshToken = accessToken.RefreshToken;
        resource.RefreshTokenEndDate = accessToken.Expiration;
        userRepository.SetRefreshTokenNonAsync(resource);
        unitOfWork.Complate();
        return accessToken;
    }

    public AccessToken ReturnAccessToken(UserResource resource)
    {
        var accessTokenExpiration = resource.RefreshTokenEndDate!.Value;
        var securityKey = SignHandler.GetSecurityKey(_tokenOptions.SecurityKey);

        var signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256Signature);

        var jwtSecurityToken = new JwtSecurityToken(
            issuer: _tokenOptions.Issuer, audience: _tokenOptions.Audience, expires: accessTokenExpiration,
            notBefore: DateTime.UtcNow, signingCredentials: signingCredentials, claims: GetClaims(resource));

        var handler = new JwtSecurityTokenHandler();
        var token = handler.WriteToken(jwtSecurityToken);

        var accessToken = new AccessToken
        {
            Token = token,
            RefreshToken = resource.RefreshToken,
            Expiration = accessTokenExpiration,
            FullName = resource.Name + " " + resource.Surname,
            UserId = resource.Id,
            CompanyId = resource.CompanyId,
            Roles = resource.Roles
        };
        return accessToken;
    }

    public void RevokeRefreshToken(UserResource resource)
    {
        resource.RefreshToken = null;
    }

    private static IEnumerable<Claim> GetClaims(UserResource resource)
    {
        var claims = new List<Claim> { new Claim(ClaimTypes.NameIdentifier, resource.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, resource.Email),
            new Claim(ClaimTypes.Name, $"{ resource.Name} { resource.Surname }"),
            new Claim(type: ClaimTypes.UserData, value: resource.Id.ToString()),
            new Claim(type: "CompanyId", value: resource.CompanyId.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())};
        return claims;
    }

    private static string CreateRefreshToken()
    {
        var numberByte = new byte[32];
        using var rnd = RandomNumberGenerator.Create();
        rnd.GetBytes(numberByte);
        return Convert.ToBase64String(numberByte);
    }
}