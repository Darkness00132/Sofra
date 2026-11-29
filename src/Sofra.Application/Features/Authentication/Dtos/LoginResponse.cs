namespace Sofra.Application.Features.Authentication.Dtos;

public record LoginResponse(
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiresAtUtc,
    AuthUserResponse User);


