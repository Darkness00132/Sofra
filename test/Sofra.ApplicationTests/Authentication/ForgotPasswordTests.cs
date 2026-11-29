using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Moq;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Jobs;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Authentication.ForgotPassword;
using Sofra.Application.Features.Authentication.Login;
using Sofra.Application.Features.Authentication.ResetPassword;
using Sofra.ApplicationTests.Setup;
using Sofra.Domain.Entities;
using Sofra.Infrastructure.Authentication;
using Sofra.Infrastructure.Persistent;
using Sofra.Infrastructure.Repositories;

namespace Sofra.ApplicationTests.Authentication;

public class ForgotPasswordTests : IDisposable
{
    private const string Password = "StrongPass123!";

    private readonly SofraDbContext _context;
    private readonly UserManager<AppUser> _userManager;
    private readonly RecordingEmailSender _emailSender = new();
    private readonly Mock<IJobScheduler> _jobScheduler = new();
    private readonly ScheduledJobRecorder _scheduledJobs;
    private readonly ITokenProvider _tokenProvider;
    private readonly ForgotPasswordCommandHandler _forgotPassword;
    private readonly ResetPasswordCommandHandler _resetPassword;
    private readonly LoginCommandHandler _login;

    public ForgotPasswordTests()
    {
        ServicesFactory.EnsureApplicationMappings();

        _context = ServicesFactory.CreateDbContext();
        _context.Database.EnsureDeleted();
        _context.Database.EnsureCreated();

        _userManager = ServicesFactory.CreateUserManager(_context);
        _scheduledJobs = new ScheduledJobRecorder(_jobScheduler);
        _tokenProvider = new JwtTokenProvider(
            _userManager,
            Options.Create(new JwtOptions
            {
                Issuer = "Sofra.Api.Test",
                Audience = "Sofra.Client.Test",
                SigningKey = "testing-only-signing-key-change-in-production-0123456789abcdef",
                AccessTokenExpiryMinutes = 15,
                RefreshTokenExpiryDays = 7,
            }),
            new Repository<RefreshToken>(_context),
            new UnitOfWork(_context));
        _forgotPassword = new ForgotPasswordCommandHandler(
            _userManager,
            new Repository<EmailOtp>(_context),
            new UnitOfWork(_context),
            _emailSender,
            _jobScheduler.Object,
            TimeProvider.System);
        _resetPassword = new ResetPasswordCommandHandler(
            _userManager,
            new Repository<EmailOtp>(_context),
            new UnitOfWork(_context),
            TimeProvider.System);
        _login = new LoginCommandHandler(_userManager, _tokenProvider);
    }

    public void Dispose()
    {
        _userManager.Dispose();
        _context.Dispose();
    }

    [Fact]
    public async Task password_reset_replaces_the_password_through_the_emailed_code()
    {
        var email = $"password.{Guid.NewGuid():N}@sofra.test";
        var user = await TestDataFactory.CreateUserAsync(_userManager, email, password: Password);

        var baseline = await _login.Handle(new LoginCommand(email, Password), CancellationToken.None);
        baseline.IsSuccess.Should().BeTrue();

        await _forgotPassword.Handle(new ForgotPasswordCommand(email), CancellationToken.None);
        var firstCode = await TestDataFactory.CaptureLatestCodeAsync(_scheduledJobs, _emailSender);
        await _forgotPassword.Handle(new ForgotPasswordCommand(email), CancellationToken.None);
        var secondCode = await TestDataFactory.CaptureLatestCodeAsync(_scheduledJobs, _emailSender);
        _scheduledJobs.Criticalities.Should().HaveCount(2);
        _scheduledJobs.Criticalities.Should().OnlyContain(criticality => criticality == JobCriticality.Critical);

        var unknownEmailResult = await _forgotPassword.Handle(new ForgotPasswordCommand($"unknown.{Guid.NewGuid():N}@sofra.test"), CancellationToken.None);
        unknownEmailResult.IsSuccess.Should().BeTrue();
        _emailSender.Sent.Should().HaveCount(2);

        var staleResult = await _resetPassword.Handle(new ResetPasswordCommand(email, firstCode, "NewPass456!"), CancellationToken.None);
        staleResult.IsFailure.Should().BeTrue();
        staleResult.Error!.Code.Should().Be("INVALID_RESET_CODE");

        var resetResult = await _resetPassword.Handle(new ResetPasswordCommand(email, secondCode, "NewPass456!"), CancellationToken.None);
        resetResult.IsSuccess.Should().BeTrue();
        _context.Set<EmailOtp>().Count(o => o.UserId == user.Id && o.UsedAt != null).Should().Be(2);

        var oldPasswordResult = await _login.Handle(new LoginCommand(email, Password), CancellationToken.None);
        oldPasswordResult.IsFailure.Should().BeTrue();
        oldPasswordResult.Error!.Code.Should().Be("INVALID_CREDENTIALS");

        var newPasswordResult = await _login.Handle(new LoginCommand(email, "NewPass456!"), CancellationToken.None);
        newPasswordResult.IsSuccess.Should().BeTrue();

        var reuseResult = await _resetPassword.Handle(new ResetPasswordCommand(email, secondCode, "AnotherPass789!"), CancellationToken.None);
        reuseResult.IsFailure.Should().BeTrue();
        reuseResult.Error!.Code.Should().Be("INVALID_RESET_CODE");
    }
}
