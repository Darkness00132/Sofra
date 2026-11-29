using MediatR;
using Sofra.Application.Common.Results;

namespace Sofra.Application.Features.Admin.SetAccountLock;

public record SetAccountLockCommand(Guid AccountId, bool Locked) : IRequest<Result>;


