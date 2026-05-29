namespace Kama.ExternalService.Module.SabtAhval.Shared;

internal enum SabtAhvalProvider
{
    ApiManagement,
    Gsb
}

internal sealed class SabtAhvalOptions
{
    public static string SectionName => "SabtAhval";

    public SabtAhvalProvider Provider { get; set; } = SabtAhvalProvider.ApiManagement;

    public string ApiManagementHost { get; set; }

    public string ApiManagementBundleId { get; set; }

    public string ApiManagementUserKey { get; set; }

    public string GsbEndpoint { get; set; }

    public string GsbUsername { get; set; }

    public string GsbPassword { get; set; }

    public string Username { get; set; }

    public string Password { get; set; }

    public string OrgCode { get; set; }

    public string OrgToken { get; set; }

    public bool UseFakeData { get; set; }

    public string FakeDataPath { get; set; }

    public string FakeImagePersonPath { get; set; }
}
