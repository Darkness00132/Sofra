using MediatR;
using Microsoft.AspNetCore.Identity;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Jobs;
using Sofra.Application.Common.Results;
using Sofra.Application.Helpers;
using Sofra.Domain.Entities;
using Sofra.Domain.Enums;

namespace Sofra.Application.Features.Authentication.ResendVerification;

public class ResendVerificationCommandHandler(
    UserManager<AppUser> userManager,
    IRepository<EmailOtp> otps,
    IUnitOfWork unitOfWork,
    IEmailSender emailSender,
    IJobScheduler jobScheduler,
    TimeProvider timeProvider) : IRequestHandler<ResendVerificationCommand, Result>
{
    public async Task<Result> Handle(
        ResendVerificationCommand request,
        CancellationToken cancellationToken)
    {
        // anti-enumeration: an unknown email answers the same as a known one
        var user = await userManager.FindByEmailAsync(request.Email);

        if (user is null || user.EmailConfirmed)
            return Result.Success();

        var activeCodes = await otps.ListAsync(
            o =>
                o.UserId == user.Id
                && o.Purpose == OtpPurpose.VerifyEmail
                && o.UsedAt == null
                && o.ExpiresAt > timeProvider.GetUtcNow().UtcDateTime,
            cancellationToken);

        foreach (var activeCode in activeCodes)
            activeCode.MarkUsed();

        var code = EmailOtp.GenerateCode();

        await otps.AddAsync(
            EmailOtp.Create(user.Id, OtpPurpose.VerifyEmail, code),
            cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        jobScheduler.Schedule(
            () => emailSender.SendAsync(
                user.Email!,
                "Sofra email verification code",
                EmailHtmlGenerator.GenerateVerificationEmail(code)),
            JobCriticality.Critical);

        return Result.Success();
    }
}
