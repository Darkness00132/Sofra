using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Authentication.Dtos;

namespace Sofra.Application.Features.Authentication.Register;

public record RegisterCommand(string Email, string Password) : IRequest<Result>;


