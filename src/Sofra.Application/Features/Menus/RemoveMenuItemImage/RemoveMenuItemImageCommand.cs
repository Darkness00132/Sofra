using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Menus.Dtos;

namespace Sofra.Application.Features.Menus.RemoveMenuItemImage;

public record RemoveMenuItemImageCommand(Guid FoodItemId) : IRequest<Result<MenuItemResponse>>;


