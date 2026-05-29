namespace Kama.ExternalService.Module.PostalCode.Shared;

internal enum PostalCodeProvider
{
    ApiManagement,
    Gsb
}

internal sealed class PostalCodeOptions
{
    public static string SectionName => "PostalCode";

    public PostalCodeProvider Provider { get; set; } = PostalCodeProvider.ApiManagement;

    public string ApiManagementHost { get; set; }

    public string ApiManagementBundleId { get; set; }

    public string ApiManagementUserKey { get; set; }

    public string ApiManagementUsername { get; set; }

    public string ApiManagementPassword { get; set; }

    public string GsbEndpoint { get; set; }

    public string GsbUsername { get; set; }

    public string GsbPassword { get; set; }

    public string GsbServiceUsername { get; set; }

    public string GsbServicePassword { get; set; }

    public bool UseFakeData { get; set; }

    public string FakeDataPath { get; set; }
}
