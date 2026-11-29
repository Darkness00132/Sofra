using System.Text.RegularExpressions;

namespace Sofra.ApplicationTests.Setup;

internal static class OtpCodeReader
{
    public static string Read(string htmlBody) =>
        Regex.Match(htmlBody, "<strong>(\\d{6})</strong>").Groups[1].Value;
}
