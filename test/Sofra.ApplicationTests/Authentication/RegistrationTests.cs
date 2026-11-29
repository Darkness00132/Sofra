using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Jobs;
using Sofra.Application.Constants;
using Sofra.Application.Features.Authentication.Register;
using Sofra.ApplicationTests.Setup;
using Sofra.Domain.Entities;
using Sofra.Domain.Enums;
using Sofra.Infrastructure.Persistent;
using Sofra.Infrastructure.Repositories;

namespace Sofra.ApplicationTests.Authentication;

public class RegistrationTests : IDisposable
{
    private const string Password = "StrongPass123!";

    private readonly SofraDbContext _context;
    private readonly UserManager<AppUser> _userManager;
    private readonly RecordingEmailSender _emailSender = new();
    private readonly Mock<IJobScheduler> _jobScheduler = new();
    private readonly ScheduledJobRecorder _scheduledJobs;
    private readonly RegisterCommandHandler _register;

    public RegistrationTests()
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
    }

    public void Dispose()
    {
        _userManager.Dispose();
        _context.Dispose();
    }

    [Fact]
    public async Task registration_creates_an_unconfirmed_customer_and_emails_a_verification_code()
    {
        var email = $"registration.{Guid.NewGuid():N}@sofra.test";

        var user = await TestDataFactory.RegisterAsync(_register, _userManager, email);
        await _scheduledJobs.RunAllAsync();

        user.EmailConfirmed.Should().BeFalse();
        (await _userManager.IsInRoleAsync(user, Roles.Customer)).Should().BeTrue();
        _context.Set<EmailOtp>().Count(o => o.UserId == user.Id && o.Purpose == OtpPurpose.VerifyEmail && o.UsedAt == null).Should().Be(1);
        _scheduledJobs.Criticalities.Should().ContainSingle().And.Contain(JobCriticality.Critical);

        var sentEmail = _emailSender.Sent.Single();
        sentEmail.To.Should().Be(email);
        sentEmail.Subject.Should().Be("Sofra email verification code");
        OtpCodeReader.Read(sentEmail.HtmlBody).Should().MatchRegex("^\\d{6}$");
    }
}
