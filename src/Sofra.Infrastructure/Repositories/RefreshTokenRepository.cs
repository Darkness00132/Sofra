using Microsoft.EntityFrameworkCore;
using Sofra.Application.Common.Interfaces;
using Sofra.Domain.Entities;
using Sofra.Infrastructure.Persistent;

namespace Sofra.Infrastructure.Repositories;

public class RefreshTokenRepository(SofraDbContext context) : Repository<RefreshToken>(context),
        IRefreshTokenRepository
{
    public Task<RefreshToken?> FindWithUserAsync(
        string token,
        CancellationToken cancellationToken = default)
   =>
        Context
            .RefreshTokens.Include(t => t.User)
            .SingleOrDefaultAsync(t => t.Token == token, cancellationToken);
}


