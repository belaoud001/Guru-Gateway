using GuruGateway.Settings.Interfaces;

namespace GuruGateway.Settings;

public class AuthSettings : ISettings
{
    public static string SectionName => "Authentication";

    public required string Authority { get; set; }

    public required string Audience { get; set; }

    public required List<string> ValidIssuers { get; set; }
}
