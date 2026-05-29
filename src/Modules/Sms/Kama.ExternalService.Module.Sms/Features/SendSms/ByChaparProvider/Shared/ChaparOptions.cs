namespace Kama.ExternalService.Module.Sms.Features.SendSms.ByChaparProvider.Shared;

internal sealed class ChaparOptions
{
    public static string SectionName => "Chapar";

    public string ApiBaseUrl { get; set; }

    public string ApiKey { get; set; }

    public string Username { get; set; }

    public string Password { get; set; }

    public string ChecksumSecret { get; set; }

    public bool UseFakeSender { get; set; }
}
