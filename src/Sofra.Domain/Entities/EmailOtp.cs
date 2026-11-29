using Sofra.Domain.Common;
using Sofra.Domain.Enums;
using Sofra.Domain.Exceptions;
using System.Security.Cryptography;
using System.Text;

namespace Sofra.Domain.Entities;

public class EmailOtp : Entity
{
    public Guid UserId { get; private set; }

    public AppUser User { get; private set; } = null!;

    public OtpPurpose Purpose { get; private set; }

    public string CodeHash { get; private set; } = string.Empty;

    public DateTime ExpiresAt { get; private set; }

    public DateTime? UsedAt { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public const int LifetimeMinutes = 10;

    private EmailOtp() { }

    public static string GenerateCode() =>
        RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");

    public static EmailOtp Create(
        Guid userId,
        OtpPurpose purpose,
        string code,
        DateTime? expiresAt = null)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("The code is required.");

        var now = TimeProvider.System.GetUtcNow().UtcDateTime;

        var resolvedExpiry = expiresAt ?? now.AddMinutes(LifetimeMinutes);

        if (resolvedExpiry <= now)
            throw new DomainException("The code expiry must be in the future.");

        return new EmailOtp
        {
            UserId = userId,
            Purpose = purpose,
            CodeHash = Hash(code),
            ExpiresAt = resolvedExpiry,
            CreatedAt = TimeProvider.System.GetUtcNow().UtcDateTime,
        };
    }

    public void MarkUsed()
    {
        if (!IsActive)
            throw new DomainException("This code was already used or has expired.");

        UsedAt = TimeProvider.System.GetUtcNow().UtcDateTime;
    }

    public bool IsActive =>
        UsedAt is null && TimeProvider.System.GetUtcNow().UtcDateTime < ExpiresAt;

    public bool Matches(string codeHash) => CodeHash == codeHash;

    public static string Hash(string code) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(code)));
}


