using Sofra.Domain.Entities;
using Sofra.Domain.Exceptions;

namespace Sofra.DomainTests;

public class RefreshTokenTests
{
    [Fact]
    public void A_refresh_token_requires_a_value()
    {
        Action create = () => RefreshTokenOf(token: "");

        create.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_refresh_token_expiry_must_be_in_the_future()
    {
        Action create = () => RefreshTokenOf(expiresAt: DateTime.UtcNow.AddDays(-1));

        create.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_refresh_token_is_active_until_it_is_revoked()
    {
        var token = RefreshTokenOf();
        token.IsActive.Should().BeTrue();

        token.Revoke();

        token.IsActive.Should().BeFalse();
        token.RevokedAt.Should().NotBeNull();
    }

    [Fact]
    public void A_refresh_token_cannot_be_revoked_twice()
    {
        var token = RefreshTokenOf();
        token.Revoke();

        Action revokeAgain = () => token.Revoke();

        revokeAgain.Should().Throw<DomainException>();
    }

    private static RefreshToken RefreshTokenOf(
        string? token = null,
        DateTime? expiresAt = null) =>
        RefreshToken.Create(
            Guid.NewGuid(),
            token ?? $"rt_{Guid.NewGuid():N}",
            expiresAt ?? DateTime.UtcNow.AddDays(7));
}
