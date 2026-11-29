using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Authentication.Register;
using Sofra.Application.Features.Authentication.VerifyEmail;
using Sofra.ApplicationTests.Setup;
using Sofra.Domain.Entities;
using Sofra.Domain.Enums;
using Sofra.Infrastructure.Persistent;
using Sofra.Infrastructure.Repositories;

namespace Sofra.ApplicationTests.Authentication;

public class EmailVerificationTests : IDisposable
{
    private const string Password = "StrongPass123!";

    private readonly SofraDbContext _context;
    private readonly UserManager<AppUser> _userManager;
    private readonly RecordingEmailSender _emailSender = new();
    private readonly Mock<IJobScheduler> _jobScheduler = new();
    private readonly ScheduledJobRecorder _scheduledJobs;
    private readonly RegisterCommandHandler _register;
    private readonly VerifyEmailCommandHandler _verifyEmail;

    public EmailVerificationTests()
    {
        ServicesFactory.EnsureApplicationMappings();

        _context = ServicesFactory.CreateDbContext();
        _context.Database.EnsureDeleted();
        _context.Database.EnsureCreated();
        TestDataFactory.SeedRoles(_context);

        _userManager = ServicesFactory.CreateUserManager(_context);
        _scheduledJobs = new ScheduledJobRecorder(_jobScheduler);
        _register = new RegisterCommandHandler(
            _userManager,
            new Repository<EmailOtp>(_context),
            new UnitOfWork(_context),
            _emailSender,
            _jobScheduler.Object,
            TimeProvider.System);
        _verifyEmail = new VerifyEmailCommandHandler(
            _userManager,
            new Repository<EmailOtp>(_context),
            new UnitOfWork(_context),
            TimeProvider.System);
    }

    public void Dispose()
    {
        _userManager.Dispose();
        _context.Dispose();
    }

    [Fact]
    public async Task email_verification_confirms_the_account_only_with_the_emailed_code()
    {
        var email = $"verification.{Guid.NewGuid():N}@sofra.test";
        var user = await TestDataFactory.RegisterAsync(_register, _userManager, email);
        var code = await TestDataFactory.CaptureLatestCodeAsync(_scheduledJobs, _emailSender);
        var wrongCode = code == "999999" ? "999998" : "999999";

        var wrongResult = await _verifyEmail.Handle(new VerifyEmailCommand(email, wrongCode), CancellationToken.None);

        wrongResult.IsFailure.Should().BeTrue();
        wrongResult.Error!.Code.Should().Be("INVALID_VERIFICATION_CODE");
        wrongResult.Error!.Type.Should().Be(ErrorType.BusinessRule);
        user.EmailConfirmed.Should().BeFalse();

        var result = await _verifyEmail.Handle(new VerifyEmailCommand(email, code), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        user.EmailConfirmed.Should().BeTrue();
        _context.Set<EmailOtp>().Single(o => o.UserId == user.Id && o.Purpose == OtpPurpose.VerifyEmail).UsedAt.Should().NotBeNull();
    }
}
