using MediatR;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Authentication.GetProfile;

namespace Sofra.Application.Features.Authentication.UpdateProfile;

public record UpdateProfileCommand(string PhoneNumber) : IRequest<Result<UserProfileResponse>>;


