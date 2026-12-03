using NUnit.Framework;

namespace Mycelium.Api.Authentication.UnitTests;

public class BCryptPasswordHasherTests
{
    private readonly BCryptPasswordHasher hasher = new();

    [Test]
    public void Hash_ProducesAHashThatVerifiesAgainstThePassword()
    {
        var hash = hasher.Hash("correct-password");

        Assert.That(hash, Is.Not.EqualTo("correct-password"));
        Assert.That(hasher.Verify("correct-password", hash), Is.True);
    }

    [Test]
    public void Verify_WrongPassword_IsFalse()
    {
        var hash = hasher.Hash("correct-password");

        Assert.That(hasher.Verify("wrong-password", hash), Is.False);
    }

    [Test]
    public void Hash_SamePasswordTwice_GivesDifferentHashes()
    {
        Assert.That(hasher.Hash("password"), Is.Not.EqualTo(hasher.Hash("password")));
    }
}
