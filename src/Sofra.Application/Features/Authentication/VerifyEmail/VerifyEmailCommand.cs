using MediatR;
using Sofra.Application.Common.Results;

namespace Sofra.Application.Features.Authentication.VerifyEmail;

public record VerifyEmailCommand(string Email, string Otp) : IRequest<Result>;


