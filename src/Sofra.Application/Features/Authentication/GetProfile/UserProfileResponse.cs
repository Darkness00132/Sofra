using Sofra.Application.Constants;

namespace Sofra.Application.Features.Authentication.GetProfile;

public record UserProfileResponse(
    Guid Id,
    string Email,
    string? PhoneNumber,
    IReadOnlyList<string> Roles);


