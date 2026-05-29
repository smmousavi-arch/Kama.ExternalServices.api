namespace Kama.ExternalService.Sdk.SabtAhval;

public sealed class SabtAhvalClientOptions
{
    public const string SectionName = "SabtAhvalClient";

    /// <summary>Base URL of the Kama External Services API (e.g. "https://api.example.com").</summary>
    public string BaseUrl { get; set; } = "";

    /// <summary>Optional API key sent as the X-Api-Key request header.</summary>
    public string? ApiKey { get; set; }

    /// <summary>Per-request timeout. Defaults to 30 seconds.</summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);
}
