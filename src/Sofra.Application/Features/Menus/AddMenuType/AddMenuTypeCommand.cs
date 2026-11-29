using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Menus.Dtos;

namespace Sofra.Application.Features.Menus.AddMenuType;

public record AddMenuTypeCommand(Guid FoodCategoryId, string Name, string? Description) : IRequest<Result<MenuTypeResponse>>;


