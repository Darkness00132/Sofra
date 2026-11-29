using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Constants;
using Sofra.Application.Features.Authentication.GetProfile;
using Sofra.Application.Features.Authentication.Register;
using Sofra.Application.Features.Authentication.UpdateProfile;
using Sofra.Application.Features.Authentication.VerifyEmail;
using Sofra.ApplicationTests.Setup;
using Sofra.Domain.Entities;
using Sofra.Infrastructure.Persistent;
using Sofra.Infrastructure.Repositories;

namespace Sofra.ApplicationTests.Authentication;

public class ProfileTests : IDisposable
{
    private const string Password = "StrongPass123!";

    private readonly SofraDbContext _context;
    private readonly UserManager<AppUser> _userManager;
    private readonly RecordingEmailSender _emailSender = new();
    private readonly Mock<IJobScheduler> _jobScheduler = new();
    private readonly ScheduledJobRecorder _scheduledJobs;
    private readonly RegisterCommandHandler _register;
    private readonly VerifyEmailCommandHandler _verifyEmail;

    public ProfileTests()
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
    public async Task profile_returns_the_signed_in_customer()
    {
        var email = $"profile.{Guid.NewGuid():N}@sofra.test";
        var user = await TestDataFactory.CreateVerifiedUserAsync(_register, _verifyEmail, _userManager, _scheduledJobs, _emailSender, email);
        var getProfile = new GetProfileQueryHandler(_userManager, new TestCurrentUser(user.Id));

        var result = await getProfile.Handle(new GetProfileQuery(), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Response!.Email.Should().Be(email);
        result.Response!.Roles.Should().ContainSingle().And.Contain(Roles.Customer);
    }

    [Fact]
    public async Task profile_updates_are_persisted()
    {
        var email = $"profile.{Guid.NewGuid():N}@sofra.test";
        var user = await TestDataFactory.CreateVerifiedUserAsync(_register, _verifyEmail, _userManager, _scheduledJobs, _emailSender, email);
        var updateProfile = new UpdateProfileCommandHandler(_userManager, new TestCurrentUser(user.Id));

        var result = await updateProfile.Handle(new UpdateProfileCommand("+20 100 000 0000"), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Response!.PhoneNumber.Should().Be("+20 100 000 0000");
        (await _userManager.FindByIdAsync(user.Id.ToString()))!.PhoneNumber.Should().Be("+20 100 000 0000");
    }
}
