using MediatR;
using Sofra.Application.Common.Results;

namespace Sofra.Application.Features.Authentication.Logout;

public record LogoutCommand(string RefreshToken) : IRequest<Result>;


