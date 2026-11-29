using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Menus.Dtos;

namespace Sofra.Application.Features.Menus.SetMenuItemAvailability;

public record SetMenuItemAvailabilityCommand(Guid FoodItemId, bool Available) : IRequest<Result<MenuItemResponse>>;


