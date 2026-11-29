using Mapster;
using MediatR;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Authentication.Dtos;

namespace Sofra.Application.Features.Authentication.RefreshAccessToken;

public class RefreshAccessTokenCommandHandler(
    IRefreshTokenRepository refreshTokens,
    IUnitOfWork unitOfWork,
    ITokenProvider tokenProvider) : IRequestHandler<RefreshAccessTokenCommand, Result<LoginResponse>>
{
    public async Task<Result<LoginResponse>> Handle(
        RefreshAccessTokenCommand request,
        CancellationToken cancellationToken)
    {
        var storedToken = await refreshTokens.FindWithUserAsync(
            request.RefreshToken,
            cancellationToken);

        if (storedToken is null || !storedToken.IsActive)
            return Result<LoginResponse>.Failure(
                Error.Unauthorized(
                    "INVALID_REFRESH_TOKEN",
                    "The refresh token is invalid or expired."));

        var user = storedToken.User;

        if (user is null)
            return Result<LoginResponse>.Failure(
                Error.Unauthorized("USER_NOT_FOUND", "The user for this session no longer exists."));

        if (!user.EmailConfirmed)
            return Result<LoginResponse>.Failure(
                Error.Unauthorized(
                    "EMAIL_NOT_CONFIRMED",
                    "Please verify your email address before refreshing your session."));

        storedToken.Revoke();

        var tokens = await tokenProvider.GenerateTokensAsync(user, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new LoginResponse(
            tokens.AccessToken,
            tokens.RefreshToken,
            tokens.AccessTokenExpiresAtUtc,
            user.Adapt<AuthUserResponse>());
    }
}


