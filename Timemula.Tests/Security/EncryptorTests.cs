using Timemula.Application.Security;
using Xunit;

namespace Timemula.Tests.Security;

public sealed class EncryptorTests
{
    [Fact]
    public void HashPassword_ShouldCreateVerifiableModernHash()
    {
        var password = "StrongPass1!";

        var hash = Encryptor.HashPassword(password);

        Assert.StartsWith("$p$", hash);
        Assert.Equal(PasswordVerificationResult.Success, Encryptor.VerifyPassword(password, hash));
    }

    [Fact]
    public void VerifyPassword_ShouldRecognizeLegacyMd5HashForRehash()
    {
        var password = "LegacyPass1!";
#pragma warning disable CS0618
        var legacyHash = Encryptor.Md5Hash(password);
#pragma warning restore CS0618

        var result = Encryptor.VerifyPassword(password, legacyHash);

        Assert.Equal(PasswordVerificationResult.SuccessRehashNeeded, result);
    }
}
