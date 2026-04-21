using Microsoft.EntityFrameworkCore;
using Timemula.Application.Security;
using Timemula.Domain;
using Timemula.Domain.Entities;
using Timemula.Persistence;
using Timemula.Persistence.Repositories.UserRepositories;
using Xunit;

namespace Timemula.Tests.Persistence;

public sealed class UserRepositoryTests
{
    [Fact]
    public async Task CheckUser_WithLegacyMd5Password_ShouldUpgradeHash()
    {
        await using var context = CreateContext();
        var repository = CreateRepository(context);

        var user = await SeedLegacyUserAsync(context, password: "LegacyPass1!", emailCode: null);

        var authenticatedUser = await repository.CheckUser("legacy@example.com", "LegacyPass1!", CancellationToken.None);

        Assert.NotNull(authenticatedUser);

        var persistedUser = await context.Users.SingleAsync(x => x.Id == user.Id);
        Assert.StartsWith("$p$", persistedUser.Password);
        Assert.Equal(PasswordVerificationResult.Success, Encryptor.VerifyPassword("LegacyPass1!", persistedUser.Password));
    }

    [Fact]
    public async Task UpdatePassword_WithCorrectOldPassword_ShouldPersistModernHash()
    {
        await using var context = CreateContext();
        var repository = CreateRepository(context);

        var user = await SeedLegacyUserAsync(context, password: "OldPass1!", emailCode: null);

        var result = await repository.UpdatePassword(new Timemula.Application.Dtos.UserPasswordResource
        {
            OldPassword = "OldPass1!",
            NewPassword = "NewPass1!",
            PasswordAgain = "NewPass1!"
        }, user.Id, CancellationToken.None);

        Assert.True(result.Status);
        Assert.Equal(1, result.StatusInt);

        var persistedUser = await context.Users.SingleAsync(x => x.Id == user.Id);
        Assert.StartsWith("$p$", persistedUser.Password);
        Assert.Equal(PasswordVerificationResult.Success, Encryptor.VerifyPassword("NewPass1!", persistedUser.Password));
        Assert.Equal(PasswordVerificationResult.Failed, Encryptor.VerifyPassword("OldPass1!", persistedUser.Password));
    }

    [Fact]
    public async Task ResetPasswordWithEmail_ShouldClearEmailCode_AndPersistModernHash()
    {
        await using var context = CreateContext();
        var repository = CreateRepository(context);

        var user = await SeedLegacyUserAsync(context, password: "OldPass1!", emailCode: "reset-code");

        var result = await repository.ResetPasswordWithEmail(new Timemula.Application.Dtos.ResetPasswordModel
        {
            Code = "reset-code",
            Password = "ResetPass1!"
        }, CancellationToken.None);

        Assert.True(result.Status);
        Assert.Equal(1, result.StatusInt);

        var persistedUser = await context.Users.SingleAsync(x => x.Id == user.Id);
        Assert.Null(persistedUser.EmailCode);
        Assert.StartsWith("$p$", persistedUser.Password);
        Assert.Equal(PasswordVerificationResult.Success, Encryptor.VerifyPassword("ResetPass1!", persistedUser.Password));
    }

    private static TimemulaDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<TimemulaDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new TimemulaDbContext(options);
    }

    private static UserRepository CreateRepository(TimemulaDbContext context) => new(context, new UnitOfWork(context));

    private static async Task<User> SeedLegacyUserAsync(TimemulaDbContext context, string password, string? emailCode)
    {
        var company = new Company
        {
            Id = 10,
            CompanyName = "Test Company",
            CompanyPhone = "5551112233",
            CompanyAddress = "Test Address",
            CityId = 1,
            DistrictId = 1,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = 1,
            CompanyId = 10,
            IsDeleted = false
        };

        var user = new User
        {
            Id = 20,
            Email = "legacy@example.com",
#pragma warning disable CS0618
            Password = Encryptor.Md5Hash(password),
#pragma warning restore CS0618
            Name = "Legacy",
            Surname = "User",
            Phone = "5551112233",
            IsActive = true,
            CompanyId = company.Id,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = 1,
            IsDeleted = false,
            EmailCode = emailCode
        };

        await context.Companies.AddAsync(company);
        await context.Users.AddAsync(user);
        await context.SaveChangesAsync();

        return user;
    }
}
