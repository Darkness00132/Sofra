using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Authentication.Dtos;

namespace Sofra.Application.Features.Authentication.RefreshAccessToken;

public record RefreshAccessTokenCommand(string RefreshToken) : IRequest<Result<LoginResponse>>;


