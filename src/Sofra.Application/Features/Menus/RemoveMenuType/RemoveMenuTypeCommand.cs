using MediatR;
using Sofra.Application.Common.Results;

namespace Sofra.Application.Features.Menus.RemoveMenuType;

public record RemoveMenuTypeCommand(Guid MenuTypeId) : IRequest<Result>;


