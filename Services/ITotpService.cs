namespace Discussions.Services;

public interface ITotpService
{
    string GenerateSecret();
    string BuildAuthenticatorUri(string email, string secret);
    byte[] BuildQrCodePng(string authenticatorUri);
    bool VerifyCode(string secret, string code);
    string Protect(string code);
    string? Unprotect(string protectedCode);
}
