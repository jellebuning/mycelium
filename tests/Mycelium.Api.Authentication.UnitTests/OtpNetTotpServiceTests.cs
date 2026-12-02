using NUnit.Framework;
using OtpNet;

namespace Mycelium.Api.Authentication.UnitTests;

public class OtpNetTotpServiceTests
{
    private readonly OtpNetTotpService service = new();

    [Test]
    public void GenerateSecret_ReturnsAValidBase32SecretOfTwentyBytes()
    {
        var secret = service.GenerateSecret();

        Assert.That(Base32Encoding.ToBytes(secret), Has.Length.EqualTo(20));
    }

    [Test]
    public void GenerateSecret_GivesDifferentSecretsEachTime()
    {
        Assert.That(service.GenerateSecret(), Is.Not.EqualTo(service.GenerateSecret()));
    }

    [Test]
    public void Verify_CurrentCode_IsTrue()
    {
        var secret = service.GenerateSecret();
        var code = new Totp(Base32Encoding.ToBytes(secret), step: 30, mode: OtpHashMode.Sha1, totpSize: 6).ComputeTotp();

        Assert.That(service.Verify(secret, code), Is.True);
    }

    [Test]
    public void Verify_WrongCode_IsFalse()
    {
        var secret = service.GenerateSecret();
        var code = new Totp(Base32Encoding.ToBytes(secret), step: 30, mode: OtpHashMode.Sha1, totpSize: 6).ComputeTotp();
        var wrong = code == "000000" ? "000001" : "000000";

        Assert.That(service.Verify(secret, wrong), Is.False);
    }
}
