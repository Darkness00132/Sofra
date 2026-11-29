using Sofra.Domain.Entities;
using Sofra.Domain.Enums;
using Sofra.Domain.Exceptions;

namespace Sofra.DomainTests;

public class EmailOtpTests
{
    [Fact]
    public void A_code_cannot_be_created_without_a_value()
    {
        Action create = () => Otp(code: "   ");

        create.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_code_cannot_be_created_with_a_past_expiry()
    {
        Action create = () => Otp(code: "123456", expiresAt: DateTime.UtcNow.AddMinutes(-1));

        create.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_code_matches_only_its_own_hash()
    {
        var otp = Otp(code: "123456");

        otp.Matches(EmailOtp.Hash("123456")).Should().BeTrue();

        otp.Matches(EmailOtp.Hash("654321")).Should().BeFalse();
    }

    [Fact]
    public void Marking_a_code_used_consumes_it()
    {
        var otp = Otp();
        otp.IsActive.Should().BeTrue();

        otp.MarkUsed();

        otp.IsActive.Should().BeFalse();
        otp.UsedAt.Should().NotBeNull();
    }

    [Fact]
    public void A_used_code_cannot_be_marked_used_again()
    {
        var otp = Otp();
        otp.MarkUsed();

        Action markUsedAgain = () => otp.MarkUsed();

        markUsedAgain.Should().Throw<DomainException>();
    }

    [Fact]
    public void A_generated_code_is_six_digits()
    {
        var code = EmailOtp.GenerateCode();

        code.Should().MatchRegex("^\\d{6}$");
    }

    private static EmailOtp Otp(string code = "123456", DateTime? expiresAt = null) =>
        EmailOtp.Create(Guid.NewGuid(), OtpPurpose.VerifyEmail, code, expiresAt);
}
