using MediatR;
using Sofra.Application.Common.Results;

namespace Sofra.Application.Features.Authentication.ResetPassword;

public record ResetPasswordCommand(string Email, string Otp, string NewPassword) : IRequest<Result>;


