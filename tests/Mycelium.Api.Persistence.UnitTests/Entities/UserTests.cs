using Mycelium.Api.Persistence.Entities;
using NUnit.Framework;

namespace Mycelium.Api.Persistence.UnitTests.Entities;

public class UserTests
{
    private static readonly DateTime Now = new(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

    [Test]
    public void Register_SetsTheCredentialsAndTheTwoFactorSecret()
    {
        var user = User.Register("alice@example.com", "hash", "SECRET");

        Assert.That(user.Email, Is.EqualTo("alice@example.com"));
        Assert.That(user.Password, Is.EqualTo("hash"));
        Assert.That(user.TwoFactorToken, Is.EqualTo("SECRET"));
        Assert.That(user.LastVerified, Is.Null);
    }

    [Test]
    public void IssueAuthenticityToken_StoresTheToken()
    {
        var user = User.Register("alice@example.com", "hash", "SECRET");

        user.IssueAuthenticityToken("token");

        Assert.That(user.AuthenticityToken, Is.EqualTo("token"));
    }

    [Test]
    public void CompleteVerification_RecordsTheVerificationAndStartsAOneMonthSession()
    {
        var user = User.Register("alice@example.com", "hash", "SECRET");

        user.CompleteVerification("refresh", Now);

        Assert.That(user.LastVerified, Is.EqualTo(Now));
        Assert.That(user.RefreshToken, Is.EqualTo("refresh"));
        Assert.That(user.RefreshTokenExpiryTime, Is.EqualTo(Now.AddMonths(1)));
    }

    [Test]
    public void HasValidRefreshToken_MatchingAndNotExpired_IsTrue()
    {
        var user = User.Register("alice@example.com", "hash", "SECRET");
        user.CompleteVerification("refresh", Now);

        Assert.That(user.HasValidRefreshToken("refresh", Now.AddDays(10)), Is.True);
    }

    [Test]
    public void HasValidRefreshToken_WrongToken_IsFalse()
    {
        var user = User.Register("alice@example.com", "hash", "SECRET");
        user.CompleteVerification("refresh", Now);

        Assert.That(user.HasValidRefreshToken("other", Now), Is.False);
    }

    [Test]
    public void HasValidRefreshToken_ExpiredOrExactlyAtExpiry_IsFalse()
    {
        var user = User.Register("alice@example.com", "hash", "SECRET");
        user.CompleteVerification("refresh", Now);

        Assert.That(user.HasValidRefreshToken("refresh", Now.AddMonths(1)), Is.False);
        Assert.That(user.HasValidRefreshToken("refresh", Now.AddMonths(2)), Is.False);
    }

    [Test]
    public void RotateRefreshToken_ReplacesTheTokenWithoutExtendingTheSession()
    {
        var user = User.Register("alice@example.com", "hash", "SECRET");
        user.CompleteVerification("refresh", Now);

        user.RotateRefreshToken("rotated");

        Assert.That(user.RefreshToken, Is.EqualTo("rotated"));
        Assert.That(user.RefreshTokenExpiryTime, Is.EqualTo(Now.AddMonths(1)));
    }
}
