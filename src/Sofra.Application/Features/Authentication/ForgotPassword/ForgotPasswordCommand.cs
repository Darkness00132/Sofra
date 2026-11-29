using MediatR;
using Sofra.Application.Common.Results;

namespace Sofra.Application.Features.Authentication.ForgotPassword;

public record ForgotPasswordCommand(string Email) : IRequest<Result>;


