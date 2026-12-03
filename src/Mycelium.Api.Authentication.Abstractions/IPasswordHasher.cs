namespace Mycelium.Api.Authentication.Abstractions;

public interface IPasswordHasher
{
    string Hash(string password);

    bool Verify(string password, string hash);
}
