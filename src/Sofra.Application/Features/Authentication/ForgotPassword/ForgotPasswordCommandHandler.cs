using MediatR;
using Microsoft.AspNetCore.Identity;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Jobs;
using Sofra.Application.Common.Results;
using Sofra.Application.Helpers;
using Sofra.Domain.Entities;
using Sofra.Domain.Enums;

namespace Sofra.Application.Features.Authentication.ForgotPassword;

public class ForgotPasswordCommandHandler(
    UserManager<AppUser> userManager,
    IRepository<EmailOtp> resetCodes,
    IUnitOfWork unitOfWork,
    IEmailSender emailSender,
    IJobScheduler jobScheduler,
    TimeProvider timeProvider) : IRequestHandler<ForgotPasswordCommand, Result>
{
    public async Task<Result> Handle(
        ForgotPasswordCommand request,
        CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);

        if (user is not null)
        {
            var activeCodes = await resetCodes.ListAsync(
                o =>
                    o.UserId == user.Id
                    && o.Purpose == OtpPurpose.ResetPassword
                    && o.UsedAt == null
                    && o.ExpiresAt > timeProvider.GetUtcNow().UtcDateTime,
                cancellationToken);

            foreach (var activeCode in activeCodes)
                activeCode.MarkUsed();

            var code = EmailOtp.GenerateCode();

            var emailOtp = EmailOtp.Create(user.Id, OtpPurpose.ResetPassword, code);

            await resetCodes.AddAsync(emailOtp, cancellationToken);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            var body = EmailHtmlGenerator.GeneratePasswordResetEmail(code);

            jobScheduler.Schedule(
                () => emailSender.SendAsync(user.Email!, "Sofra password reset code", body),
                JobCriticality.Critical);
        }

        return Result.Success();
    }
}


