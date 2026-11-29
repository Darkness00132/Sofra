using MediatR;
using Microsoft.AspNetCore.Identity;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Results;
using Sofra.Domain.Entities;
using Sofra.Domain.Enums;

namespace Sofra.Application.Features.Authentication.VerifyEmail;

public class VerifyEmailCommandHandler(
    UserManager<AppUser> userManager,
    IRepository<EmailOtp> otps,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : IRequestHandler<VerifyEmailCommand, Result>
{
    public async Task<Result> Handle(
        VerifyEmailCommand request,
        CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);

        if (user is null)
            return Result.Failure(
                Error.NotFound("USER_NOT_FOUND", "No account matches this email."));

        if (user.EmailConfirmed)
            return Result.Success();

        var codeHash = EmailOtp.Hash(request.Otp);

        var verificationCode = await otps.SingleOrDefaultAsync(
            o =>
                o.UserId == user.Id
                && o.Purpose == OtpPurpose.VerifyEmail
                && o.CodeHash == codeHash
                && o.UsedAt == null
                && o.ExpiresAt > timeProvider.GetUtcNow().UtcDateTime,
            cancellationToken);

        if (verificationCode is null)
            return InvalidCode();

        user.EmailConfirmed = true;

        verificationCode.MarkUsed();

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private static Result InvalidCode() =>
        Result.Failure(
            Error.BusinessRule(
                "INVALID_VERIFICATION_CODE",
                "The verification code is invalid or has expired."));
}


