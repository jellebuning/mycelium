namespace Mycelium.Api.Persistence.Entities;

public sealed class User
{
    public int Id { get; set; }
    public int OrganisationId { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; }
    public UserType Type { get; set; }
    public string? AuthenticityToken { get; set; }
    public string? TwoFactorToken { get; set; }
    public DateTime? LastVerified { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime RefreshTokenExpiryTime { get; set; }

    public Organisation Organisation { get; init; } = null!;

    public static User Register(string email, string passwordHash, string twoFactorSecret) => new()
    {
        Email = email,
        Password = passwordHash,
        TwoFactorToken = twoFactorSecret
    };

    public void IssueAuthenticityToken(string authenticityToken) => AuthenticityToken = authenticityToken;

    public bool HasValidRefreshToken(string refreshToken, DateTime utcNow) =>
        RefreshToken == refreshToken && RefreshTokenExpiryTime > utcNow;

    public void RotateRefreshToken(string refreshToken) => RefreshToken = refreshToken;

    public void CompleteVerification(string refreshToken, DateTime utcNow)
    {
        LastVerified = utcNow;
        RefreshToken = refreshToken;
        RefreshTokenExpiryTime = utcNow.AddMonths(1);
    }
}

public enum UserType
{
    User,
    Device
}
