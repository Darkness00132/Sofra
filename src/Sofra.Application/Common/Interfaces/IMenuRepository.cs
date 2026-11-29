using Sofra.Application.Features.Menus.Dtos;

namespace Sofra.Application.Common.Interfaces;

public interface IMenuRepository
{
    Task<MyMenuResponse> GetMyMenuAsync(
        Guid restaurantId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MenuTypeResponse>> GetPublicMenuTypesAsync(
        Guid restaurantId,
        CancellationToken cancellationToken = default);
}


