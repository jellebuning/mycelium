namespace Mycelium.Api.Authentication.Abstractions;

public interface ITotpService
{
    string GenerateSecret();

    bool Verify(string secret, string code);
}
