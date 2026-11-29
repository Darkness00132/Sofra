using MediatR;
using Sofra.Application.Common.Results;

namespace Sofra.Application.Features.Authentication.ResendVerification;

public record ResendVerificationCommand(string Email) : IRequest<Result>;
