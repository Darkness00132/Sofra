using Microsoft.AspNetCore.Identity;
using Sofra.Application.Constants;
using Sofra.Application.Features.Authentication.Register;
using Sofra.Application.Features.Authentication.VerifyEmail;
using Sofra.Domain.Entities;
using Sofra.Infrastructure.Persistent;

namespace Sofra.ApplicationTests.Setup;

internal static class TestDataFactory
{
    public static void SeedRoles(SofraDbContext context)
    {
        context.Roles.AddRange(
            Roles.All.Select(name => new AppRole { Name = name, NormalizedName = name.ToUpperInvariant() }));

        context.SaveChanges();
    }

    public static async Task<AppUser> RegisterAsync(
        RegisterCommandHandler register,
        UserManager<AppUser> userManager,
        string email,
        string password = "StrongPass123!")
    {
        var result = await register.Handle(new RegisterCommand(email, password), CancellationToken.None);

        if (result.IsFailure)
            throw new InvalidOperationException(result.Error!.Code);

        return (await userManager.FindByEmailAsync(email))!;
    }

    public static async Task<string> CaptureLatestCodeAsync(ScheduledJobRecorder scheduledJobs, RecordingEmailSender emailSender)
    {
        await scheduledJobs.RunAllAsync();

        return OtpCodeReader.Read(emailSender.Sent.Last().HtmlBody);
    }

    public static async Task VerifyAsync(VerifyEmailCommandHandler verifyEmail, string email, string code)
    {
        var result = await verifyEmail.Handle(new VerifyEmailCommand(email, code), CancellationToken.None);

        if (result.IsFailure)
            throw new InvalidOperationException(result.Error!.Code);
    }

    public static async Task<AppUser> CreateVerifiedUserAsync(
        RegisterCommandHandler register,
        VerifyEmailCommandHandler verifyEmail,
        UserManager<AppUser> userManager,
        ScheduledJobRecorder scheduledJobs,
        RecordingEmailSender emailSender,
        string email,
        string password = "StrongPass123!")
    {
        var user = await RegisterAsync(register, userManager, email, password);

        var code = await CaptureLatestCodeAsync(scheduledJobs, emailSender);

        await VerifyAsync(verifyEmail, email, code);

        return user;
    }

    public static async Task<AppUser> CreateUserAsync(
        UserManager<AppUser> userManager,
        string? email = null,
        string? userName = null,
        string password = "StrongPass123!",
        bool emailConfirmed = true)
    {
        var uniqueId = Guid.NewGuid().ToString("N")[..8];

        var resolvedEmail = email ?? $"user.{uniqueId}@sofra.test";

        var resolvedUserName = userName ?? resolvedEmail;

        var user = new AppUser
        {
            UserName = resolvedUserName,
            Email = resolvedEmail,
            EmailConfirmed = emailConfirmed,
        };

        var result = await userManager.CreateAsync(user, password);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));

            throw new InvalidOperationException($"Failed to create test user: {errors}");
        }

        return user;
    }

    public static RefreshToken CreateRefreshToken(
        Guid? userId = null,
        string? token = null,
        DateTime? expiresAt = null,
        bool revoke = false)
    {
        var resolvedUserId = userId ?? Guid.NewGuid();

        var resolvedToken = token ?? $"rt_{Guid.NewGuid():N}";

        var resolvedExpiresAt = expiresAt ?? DateTime.UtcNow.AddDays(7);

        var refreshToken = RefreshToken.Create(resolvedUserId, resolvedToken, resolvedExpiresAt);

        if (revoke)
            refreshToken.Revoke();

        return refreshToken;
    }
}


