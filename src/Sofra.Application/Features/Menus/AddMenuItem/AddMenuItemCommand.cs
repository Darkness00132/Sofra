using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Menus.Dtos;
using Sofra.Domain.Enums;

namespace Sofra.Application.Features.Menus.AddMenuItem;

public record AddMenuItemCommand(
    Guid MenuTypeId,
    string Name,
    string Description,
    decimal Price,
    FoodAvailability Availability = FoodAvailability.Available) : IRequest<Result<MenuItemResponse>>;


