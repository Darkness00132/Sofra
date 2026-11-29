using MediatR;
using Sofra.Application.Common.Results;

namespace Sofra.Application.Features.Authentication.GetProfile;

public record GetProfileQuery : IRequest<Result<UserProfileResponse>>;


