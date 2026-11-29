using Sofra.Domain.Entities;

namespace Sofra.Application.Common.Interfaces;

public interface ITokenProvider
{
    Task<TokenPair> GenerateTokensAsync(
        AppUser user,
        CancellationToken cancellationToken = default);
}


