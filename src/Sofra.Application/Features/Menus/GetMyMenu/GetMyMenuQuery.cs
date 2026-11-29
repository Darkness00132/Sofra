using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Menus.Dtos;

namespace Sofra.Application.Features.Menus.GetMyMenu;

public record GetMyMenuQuery : IRequest<Result<MyMenuResponse>>;


