namespace Sofra.Application.Common.Interfaces;

public record TokenPair(string AccessToken, string RefreshToken, DateTime AccessTokenExpiresAtUtc);


