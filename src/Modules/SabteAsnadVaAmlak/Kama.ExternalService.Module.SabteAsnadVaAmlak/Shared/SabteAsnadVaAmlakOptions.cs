namespace Kama.ExternalService.Module.SabteAsnadVaAmlak.Shared;

internal enum SabteAsnadVaAmlakProvider
{
    ApiManagement,
    Gsb
}

internal sealed class SabteAsnadVaAmlakOptions
{
    public static string SectionName => "SabteAsnadVaAmlak";

    public SabteAsnadVaAmlakProvider Provider { get; set; } = SabteAsnadVaAmlakProvider.ApiManagement;

    public string GsbEndpoint { get; set; } = "";
    public string GsbUsername { get; set; } = "";
    public string GsbPassword { get; set; } = "";
    public string GsbServiceUsername { get; set; } = "";
    public string GsbServicePassword { get; set; } = "";
    // Verify SoapNamespace against WSDL at {GsbEndpoint}?wsdl
    public string GsbSoapNamespace { get; set; } = "";

    // GSB endpoints for legal-person-review operations (full URLs).
    public string GsbRequestNatinalCodeEndpoint { get; set; } = "";
    public string GsbReviewNatinalCodeEndpoint { get; set; } = "";
    public string GsbChangeNatinalCodeEndpoint { get; set; } = "";
    public string GsbAddSuspendNatinalCodeEndpoint { get; set; } = "";
    public string GsbRemoveSuspendNatinalCodeEndpoint { get; set; } = "";
    public string GsbActivateNatinalCodeEndpoint { get; set; } = "";
    public string GsbDeActivateNatinalCodeEndpoint { get; set; } = "";
    public string GsbIsManagerEndpoint { get; set; } = "";

    public string ApiManagementHost { get; set; } = "";
    public string ApiManagementBundleId { get; set; } = "";
    public string ApiManagementUserKey { get; set; } = "";

    // ApiManagement-specific bundle/user-key pairs (may differ per gateway product).
    public string LegalPersonReviewBundleId { get; set; } = "";
    public string LegalPersonReviewUserKey { get; set; } = "";
    public string IsManagerBundleId { get; set; } = "";
    public string IsManagerUserKey { get; set; } = "";
    public string DocumentFlowChangeBundleId { get; set; } = "";
    public string DocumentFlowChangeUserKey { get; set; } = "";

    public string ApiManagementUsername { get; set; } = "";
    public string ApiManagementPassword { get; set; } = "";

    public bool UseFakeData { get; set; }
}
