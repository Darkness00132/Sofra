using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Authentication.Dtos;

namespace Sofra.Application.Features.Authentication.Login;

public record LoginCommand(string Email, string Password) : IRequest<Result<LoginResponse>>;


