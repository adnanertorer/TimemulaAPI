using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Timemula.Application.Security.UserSecurity;
using Timemula.Infrastructure.Auth;

namespace Timemula.Infrastructure;

public static class ServiceCollectionExtensions
{
    private const int MinimumSecurityKeyLength = 32;

    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IUserTokenHandler, UserTokenHandler>();

        services.Configure<UserTokenOptions>(configuration.GetSection("UserTokenOptions"));

        var tokenOptions = configuration.GetSection("UserTokenOptions").Get<UserTokenOptions>();
        if (tokenOptions == null)
        {
            throw new InvalidOperationException("UserTokenOptions yapilandirma bolumunde eksik veya hatali.");
        }

        if (string.IsNullOrWhiteSpace(tokenOptions.Issuer) ||
            string.IsNullOrWhiteSpace(tokenOptions.Audience) ||
            string.IsNullOrWhiteSpace(tokenOptions.SecurityKey))
        {
            throw new InvalidOperationException("JWT yapilandirmasi eksik. Issuer, Audience ve SecurityKey degerleri zorunludur.");
        }

        if (tokenOptions.SecurityKey.Length < MinimumSecurityKeyLength)
        {
            throw new InvalidOperationException($"JWT SecurityKey en az {MinimumSecurityKeyLength} karakter olmali.");
        }

        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultSignInScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.IncludeErrorDetails = false;
                options.RequireHttpsMetadata = false;
                options.SaveToken = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateAudience = true,
                    ValidateIssuer = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    RequireExpirationTime = true,
                    RequireSignedTokens = true,
                    ValidIssuer = tokenOptions.Issuer,
                    ValidAudience = tokenOptions.Audience,
                    IssuerSigningKey = SignHandler.GetSecurityKey(tokenOptions.SecurityKey),
                    ClockSkew = TimeSpan.Zero
                };
            });

        return services;
    }
}
