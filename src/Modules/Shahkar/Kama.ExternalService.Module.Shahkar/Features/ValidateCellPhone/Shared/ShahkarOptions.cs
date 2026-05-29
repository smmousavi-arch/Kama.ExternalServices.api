namespace Kama.ExternalService.Module.Shahkar.Features.ValidateCellPhone.Shared;

internal enum ShahkarProvider
{
    ApiManagement,
    Gsb
}

internal sealed class ShahkarOptions
{
    public static string SectionName => "shahkar";

    public ShahkarProvider Provider { get; set; } = ShahkarProvider.ApiManagement;

    public string ApiManagementHost { get; set; }

    public string ApiManagementBundleId { get; set; }

    public string ApiManagementUserKey { get; set; }

    public string GsbEndpoint { get; set; }

    public string GsbUsername { get; set; }

    public string GsbPassword { get; set; }

    public string Username { get; set; }

    public string Password { get; set; }

    public bool UseFakeData { get; set; }

    public string FakeDataPath { get; set; }
}
