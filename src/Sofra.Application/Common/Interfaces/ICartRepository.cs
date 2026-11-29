using Sofra.Application.Features.Carts.Dtos;
using Sofra.Domain.Entities;

namespace Sofra.Application.Common.Interfaces;

public interface ICartRepository : IRepository<Cart>
{
    Task<Cart?> FindForUserAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<CartResponse?> GetForUserAsync(Guid userId, CancellationToken cancellationToken = default);
}


