using MediatR;
using Microsoft.AspNetCore.Identity;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Jobs;
using Sofra.Application.Common.Results;
using Sofra.Application.Constants;
using Sofra.Application.Helpers;
using Sofra.Domain.Entities;
using Sofra.Domain.Enums;

namespace Sofra.Application.Features.Authentication.Register;

public class RegisterCommandHandler(
    UserManager<AppUser> userManager,
    IRepository<EmailOtp> otps,
    IUnitOfWork unitOfWork,
    IEmailSender emailSender,
    IJobScheduler jobScheduler,
    TimeProvider timeProvider) : IRequestHandler<RegisterCommand, Result>
{
    public async Task<Result> Handle(
        RegisterCommand request,
        CancellationToken cancellationToken)
    {
        if (await userManager.FindByEmailAsync(request.Email) is not null)
            return Result.Failure(
                Error.Conflict(
                    "EMAIL_ALREADY_REGISTERED",
                    "An account with this email already exists."));

        var user = new AppUser { UserName = request.Email, Email = request.Email };

        user.EmailConfirmed = false;

        var createResult = await userManager.CreateAsync(user, request.Password);

        if (!createResult.Succeeded)
        {
            var description = string.Join(" ", createResult.Errors.Select(e => e.Description));

            return Result.Failure(
                Error.Validation("REGISTRATION_INVALID", description));
        }

        var roleResult = await userManager.AddToRoleAsync(user, Roles.Customer);

        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(user);

            return Result.Failure(
                Error.Internal(
                    "ROLE_ASSIGNMENT_FAILED",
                    "The new account could not be assigned the Customer role."));
        }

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

        var subject = "Sofra email verification code";

        var body = EmailHtmlGenerator.GenerateVerificationEmail(code);

        jobScheduler.Schedule(
            () => emailSender.SendAsync(user.Email!, subject, body),
            JobCriticality.Critical);

        return Result.Success();
    }
}


