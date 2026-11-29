using Sofra.Application.Common.Interfaces;

namespace Sofra.ApplicationTests.Setup;

/// <summary>
/// Spy email sender capturing every email the handlers generate, so the OTP
/// codes the flows need can be read straight from the rendered email body.
/// </summary>
internal sealed class RecordingEmailSender : IEmailSender
{
    public List<(string To, string Subject, string HtmlBody)> Sent { get; } = [];

    public Task SendAsync(
        string to,
        string subject,
        string htmlBody,
        CancellationToken cancellationToken = default)
    {
        Sent.Add((to, subject, htmlBody));
        return Task.CompletedTask;
    }
}
