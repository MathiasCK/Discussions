using System.Security.Cryptography;
using Microsoft.AspNetCore.DataProtection;
using OtpNet;
using QRCoder;

namespace Discussions.Services;

public class TotpService : ITotpService
{
    private const string Issuer = "Discussions";

    private readonly IDataProtector _protector;
    private readonly ILogger<TotpService> _logger;

    public TotpService(IDataProtectionProvider provider, ILogger<TotpService> logger)
    {
        _protector = provider.CreateProtector("Discussions.Totp.v1");
        _logger = logger;
    }

    public string GenerateSecret()
    {
        byte[] secret = KeyGeneration.GenerateRandomKey(20);
        return Base32Encoding.ToString(secret);
    }

    public string BuildAuthenticatorUri(string email, string secret)
    {
        string label = Uri.EscapeDataString($"{Issuer}:{email}");
        string issuer = Uri.EscapeDataString(Issuer);

        return $"otpauth://totp/{Issuer}:{email}?secret={secret}&issuer={Issuer}";
    }

    public byte[] BuildQrCodePng(string authenticatorUri)
    {
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(authenticatorUri, QRCodeGenerator.ECCLevel.Q);

        return new PngByteQRCode(data).GetGraphic(8);
    }

    public bool VerifyCode(string secret, string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            _logger.LogWarning("Verification code is null or whitespace.");
            return false;
        }

        var totp = new Totp(Base32Encoding.ToBytes(secret));

        return totp.VerifyTotp(code.Trim(), out _, new VerificationWindow(previous: 1, future: 1));
    }

    public string Protect(string secret) => _protector.Protect(secret);

    public string? Unprotect(string protectedSecret)
    {
        try
        {
            return _protector.Unprotect(protectedSecret);
        }
        catch (CryptographicException e)
        {
            _logger.LogError(e, "Could not unprotect a TOTP secret");
            return null;
        }
    }
}
