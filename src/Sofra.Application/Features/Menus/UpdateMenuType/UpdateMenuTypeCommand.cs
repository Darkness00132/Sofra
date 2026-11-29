using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Menus.Dtos;

namespace Sofra.Application.Features.Menus.UpdateMenuType;

public record UpdateMenuTypeCommand(Guid MenuTypeId, string Name, string? Description) : IRequest<Result<MenuTypeResponse>>;


