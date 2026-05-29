namespace Kama.ExternalService.Module.Sms.Features.SendSms.ByMagfaProvider.Shared;

internal sealed class MagfaOptions
{
    public static string SectionName => "Magfa";

    public string Host { get; set; }

    public string Domain { get; set; }

    public string Username { get; set; }

    public string Password { get; set; }

    public string SenderNumber { get; set; }

    public bool UseFakeSender { get; set; }
}

