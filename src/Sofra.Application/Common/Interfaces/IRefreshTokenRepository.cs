using Sofra.Domain.Entities;

namespace Sofra.Application.Common.Interfaces;

public interface IRefreshTokenRepository : IRepository<RefreshToken>
{
    Task<RefreshToken?> FindWithUserAsync(
        string token,
        CancellationToken cancellationToken = default);
}


