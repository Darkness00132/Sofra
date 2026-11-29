using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Menus.Dtos;

namespace Sofra.Application.Features.Menus.UpdateMenuItem;

public record UpdateMenuItemCommand(Guid FoodItemId, string Name, string Description, decimal Price) : IRequest<Result<MenuItemResponse>>;


