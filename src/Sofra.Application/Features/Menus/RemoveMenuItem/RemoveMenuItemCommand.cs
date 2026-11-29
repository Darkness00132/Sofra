using MediatR;
using Sofra.Application.Common.Results;

namespace Sofra.Application.Features.Menus.RemoveMenuItem;

public record RemoveMenuItemCommand(Guid FoodItemId) : IRequest<Result>;


