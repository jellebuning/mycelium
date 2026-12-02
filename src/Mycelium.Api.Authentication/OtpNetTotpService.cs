using Mycelium.Api.Authentication.Abstractions;
using OtpNet;

namespace Mycelium.Api.Authentication;

public sealed class OtpNetTotpService : ITotpService
{
    private const int SecretLength = 20;
    private const int StepSeconds = 30;
    private const int CodeLength = 6;

    public string GenerateSecret() => Base32Encoding.ToString(KeyGeneration.GenerateRandomKey(SecretLength));

    public bool Verify(string secret, string code)
    {
        var totp = new Totp(Base32Encoding.ToBytes(secret), step: StepSeconds, mode: OtpHashMode.Sha1, totpSize: CodeLength);
        return totp.VerifyTotp(code, out _, window: VerificationWindow.RfcSpecifiedNetworkDelay);
    }
}
