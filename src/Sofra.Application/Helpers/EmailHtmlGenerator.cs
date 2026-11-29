using Sofra.Domain.Entities;

namespace Sofra.Application.Helpers;

public static class EmailHtmlGenerator
{
    public static string GenerateVerificationEmail(string code) =>
        Wrap(
            "Verify your email",
            $"""
            <p>Your verification code is <strong>{code}</strong>. It expires in {EmailOtpLifetime()} minutes.</p>
            <p>Enter this code to verify your address and unlock your account. Until then you cannot sign in to Sofra.</p>
            <p>If you did not create a Sofra account, you can ignore this email.</p>
            """);

    public static string GeneratePasswordResetEmail(string code) =>
        Wrap(
            "Reset your password",
            $"""
            <p>Your password reset code is <strong>{code}</strong>. It expires in {EmailOtpLifetime()} minutes.</p>
            <p>If you did not request a password reset, you can ignore this email.</p>
            """);

    private static string Wrap(string title, string body) => $"""
        <!DOCTYPE html>
        <html>
        <head>
            <meta charset="utf-8" />
            <title>{title}</title>
        </head>
        <body style="font-family: Arial, sans-serif; background-color: #f6f6f6; padding: 24px;">
            {Header(title)}
            <div style="background-color: #ffffff; padding: 24px; border-radius: 8px; max-width: 480px; margin: 0 auto;">
                {body}
            </div>
            {Footer()}
        </body>
        </html>
        """;

    private static string Header(string title) => $"""
        <div style="text-align: center; margin-bottom: 16px;">
            <h1 style="color: #ff6b35; margin: 0;">Sofra</h1>
            <h2 style="color: #333333; font-weight: normal;">{title}</h2>
        </div>
        """;

    private static string Footer() => """
        <div style="text-align: center; margin-top: 16px; color: #888888; font-size: 12px;">
            <p>&copy; Sofra. All rights reserved.</p>
        </div>
        """;

    private static int EmailOtpLifetime() => EmailOtp.LifetimeMinutes;
}


