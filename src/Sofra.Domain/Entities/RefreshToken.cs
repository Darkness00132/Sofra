using Sofra.Domain.Common;
using Sofra.Domain.Exceptions;

namespace Sofra.Domain.Entities;

public class RefreshToken : Entity
{
    public Guid UserId { get; private set; }

    public AppUser User { get; private set; } = null!;

    public string Token { get; private set; } = string.Empty;

    public DateTime ExpiresAt { get; private set; }

    public DateTime? RevokedAt { get; private set; }

    public DateTime CreatedAt { get; private set; }

    private RefreshToken() { }

    public static RefreshToken Create(Guid userId, string token, DateTime expiresAt)
    {
        if (string.IsNullOrWhiteSpace(token))
            throw new DomainException("Refresh token value is required.");

        if (expiresAt <= TimeProvider.System.GetUtcNow().UtcDateTime)
            throw new DomainException("Refresh token expiry must be in the future.");

        return new RefreshToken
        {
            UserId = userId,
            Token = token,
            ExpiresAt = expiresAt,
            CreatedAt = TimeProvider.System.GetUtcNow().UtcDateTime,
        };
    }

    public void Revoke()
    {
        if (RevokedAt is not null)
            throw new DomainException("Refresh token is already revoked.");

        RevokedAt = TimeProvider.System.GetUtcNow().UtcDateTime;
    }

    public bool IsActive =>
        RevokedAt is null && TimeProvider.System.GetUtcNow().UtcDateTime < ExpiresAt;
}


