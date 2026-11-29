using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Moq;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Results;
using Sofra.Application.Features.Authentication.Login;
using Sofra.Application.Features.Authentication.Logout;
using Sofra.Application.Features.Authentication.RefreshAccessToken;
using Sofra.Application.Features.Authentication.Register;
using Sofra.Application.Features.Authentication.VerifyEmail;
using Sofra.ApplicationTests.Setup;
using Sofra.Domain.Entities;
using Sofra.Infrastructure.Authentication;
using Sofra.Infrastructure.Persistent;
using Sofra.Infrastructure.Repositories;

namespace Sofra.ApplicationTests.Authentication;

public class SessionTests : IDisposable
{
    private const string Password = "StrongPass123!";

    private readonly SofraDbContext _context;
    private readonly UserManager<AppUser> _userManager;
    private readonly RecordingEmailSender _emailSender = new();
    private readonly Mock<IJobScheduler> _jobScheduler = new();
    private readonly ScheduledJobRecorder _scheduledJobs;
    private readonly ITokenProvider _tokenProvider;
    private readonly RegisterCommandHandler _register;
    private readonly VerifyEmailCommandHandler _verifyEmail;
    private readonly LoginCommandHandler _login;
    private readonly RefreshAccessTokenCommandHandler _refresh;
    private readonly LogoutCommandHandler _logout;

    public SessionTests()
    {
        ServicesFactory.EnsureApplicationMappings();

        _context = ServicesFactory.CreateDbContext();
        _context.Database.EnsureDeleted();
        _context.Database.EnsureCreated();
        TestDataFactory.SeedRoles(_context);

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
        _login = new LoginCommandHandler(_userManager, _tokenProvider);
        _refresh = new RefreshAccessTokenCommandHandler(
            new RefreshTokenRepository(_context),
            new UnitOfWork(_context),
            _tokenProvider);
        _logout = new LogoutCommandHandler(new Repository<RefreshToken>(_context), new UnitOfWork(_context));
    }

    public void Dispose()
    {
        _userManager.Dispose();
        _context.Dispose();
    }

    [Fact]
    public async Task refreshing_rotates_the_refresh_token()
    {
        var email = $"session.{Guid.NewGuid():N}@sofra.test";
        var user = await TestDataFactory.CreateVerifiedUserAsync(_register, _verifyEmail, _userManager, _scheduledJobs, _emailSender, email);
        var session = (await _login.Handle(new LoginCommand(email, Password), CancellationToken.None)).Response!;

        var result = await _refresh.Handle(new RefreshAccessTokenCommand(session.RefreshToken), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Response!.RefreshToken.Should().NotBe(session.RefreshToken);
        result.Response!.User.Id.Should().Be(user.Id);
        _context.Set<RefreshToken>().Single(t => t.Token == session.RefreshToken).RevokedAt.Should().NotBeNull();
        _context.Set<RefreshToken>().Count(t => t.UserId == user.Id).Should().Be(2);
    }

    [Fact]
    public async Task sign_out_revokes_the_refresh_token()
    {
        var email = $"session.{Guid.NewGuid():N}@sofra.test";
        await TestDataFactory.CreateVerifiedUserAsync(_register, _verifyEmail, _userManager, _scheduledJobs, _emailSender, email);
        var session = (await _login.Handle(new LoginCommand(email, Password), CancellationToken.None)).Response!;

        var result = await _logout.Handle(new LogoutCommand(session.RefreshToken), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        _context.Set<RefreshToken>().Single(t => t.Token == session.RefreshToken).RevokedAt.Should().NotBeNull();

        var revokedResult = await _refresh.Handle(new RefreshAccessTokenCommand(session.RefreshToken), CancellationToken.None);

        revokedResult.IsFailure.Should().BeTrue();
        revokedResult.Error!.Code.Should().Be("INVALID_REFRESH_TOKEN");
        revokedResult.Error!.Type.Should().Be(ErrorType.Unauthorized);
    }
}
