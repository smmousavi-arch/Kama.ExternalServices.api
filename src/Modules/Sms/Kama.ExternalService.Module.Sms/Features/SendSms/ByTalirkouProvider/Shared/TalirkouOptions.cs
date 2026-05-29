namespace Kama.ExternalService.Module.Sms.Features.SendSms.ByTalirkouProvider.Shared;

internal sealed class TalirkouOptions
{
    public static string SectionName => "Talirkou";

    public string TokenUrl { get; set; }

    public string ApiUrl { get; set; }

    /// <summary>Base64-encoded client credentials (clientId:clientSecret) for the token endpoint Basic auth.</summary>
    public string ClientCredentials { get; set; }

    public string Username { get; set; }

    public string Password { get; set; }

    public string PanelUsername { get; set; }

    public string PanelPassword { get; set; }

    public string Pid { get; set; }

    public string PanelSenderNumber { get; set; }

    public bool UseFakeSender { get; set; }
}
