namespace Kama.ExternalService.Module.BonyadShahid.Shared;

internal enum BonyadShahidProvider
{
    ApiManagement,
    Gsb
}

internal sealed class BonyadShahidOptions
{
    public static string SectionName => "BonyadShahid";

    public BonyadShahidProvider Provider { get; set; } = BonyadShahidProvider.ApiManagement;

    public string GsbEndpoint { get; set; } = "";

    public string GsbUsername { get; set; } = "";

    public string GsbPassword { get; set; } = "";

    public string GsbServiceUsername { get; set; } = "";

    public string GsbServicePassword { get; set; } = "";

    public string ApiManagementHost { get; set; } = "";

    public string ApiManagementBundleId { get; set; } = "";

    public string ApiManagementUserKey { get; set; } = "";

    public string ApiManagementUsername { get; set; } = "";

    public string ApiManagementPassword { get; set; } = "";

    public bool UseFakeData { get; set; }
}
