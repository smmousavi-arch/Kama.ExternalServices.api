namespace Kama.ExternalService.Module.CentralBank.ShebaInquiry.Shared;

public sealed class CentralBankOptions
{
    public const string SectionName = "CentralBank";

    public string BaseUrl { get; set; } = string.Empty;
    public string BundleId { get; set; } = string.Empty;
    public string UserKey { get; set; } = string.Empty;
    public string Authorization { get; set; } = string.Empty;
    public bool UseFakeService { get; set; }
}
