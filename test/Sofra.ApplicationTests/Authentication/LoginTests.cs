using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Moq;
using Sofra.Application.Common.Interfaces;
using Sofra.Application.Common.Results;
using Sofra.Application.Constants;
using Sofra.Application.Features.Authentication.Login;
using Sofra.Application.Features.Authentication.Register;
using Sofra.Application.Features.Authentication.VerifyEmail;
using Sofra.ApplicationTests.Setup;
using Sofra.Domain.Entities;
using Sofra.Domain.Enums;
using Sofra.Infrastructure.Authentication;
using Sofra.Infrastructure.Persistent;
using Sofra.Infrastructure.Repositories;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Sofra.ApplicationTests.Authentication;

public class LoginTests : IDisposable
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

    public LoginTests()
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
    }

    public void Dispose()
    {
        _userManager.Dispose();
        _context.Dispose();
    }

    [Fact]
    public async Task login_rejects_unconfirmed_accounts()
    {
        var email = $"login.{Guid.NewGuid():N}@sofra.test";
        await TestDataFactory.RegisterAsync(_register, _userManager, email);

        var result = await _login.Handle(new LoginCommand(email, Password), CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("EMAIL_NOT_CONFIRMED");
        result.Error!.Type.Should().Be(ErrorType.Unauthorized);
    }

    [Fact]
    public async Task login_issues_a_session_with_a_real_jwt_and_a_refresh_token()
    {
        var email = $"login.{Guid.NewGuid():N}@sofra.test";
        var user = await TestDataFactory.CreateVerifiedUserAsync(_register, _verifyEmail, _userManager, _scheduledJobs, _emailSender, email);

        var result = await _login.Handle(new LoginCommand(email, Password), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Response!.User.Id.Should().Be(user.Id);
        result.Response!.User.Email.Should().Be(email);
        result.Response!.AccessTokenExpiresAtUtc.Should().BeAfter(DateTime.UtcNow);

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(result.Response!.AccessToken);
        jwt.Claims.Single(c => c.Type == JwtRegisteredClaimNames.Sub).Value.Should().Be(user.Id.ToString());
        jwt.Claims.Single(c => c.Type == ClaimTypes.Role).Value.Should().Be(Roles.Customer);
        _context.Set<RefreshToken>().Single(t => t.Token == result.Response!.RefreshToken).RevokedAt.Should().BeNull();
    }
}
