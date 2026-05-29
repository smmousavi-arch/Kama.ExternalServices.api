namespace Kama.ExternalService.Module.ICT.Shared;

internal sealed class IctOptions
{
    public static string SectionName => "ICT";

    public string ApiManagementHost { get; set; } = "http://apimgateway.edolat.ir";

    // GSB ICT direct (GetExcelLink, GetParticipateDaily)
    public string GsbIctTokenHost { get; set; } = "";
    public string GsbIctHost { get; set; } = "";
    public string GsbIctBasicAuth { get; set; } = "";
    public string GsbIctStaticToken { get; set; } = "";

    // PresentingDailyReport gateway (GetParticipateDailyFromGateway)
    public string PresentingDailyBundleId { get; set; } = "";
    public string PresentingDailyUserKey { get; set; } = "";
    public string PresentingDailyBasicAuth { get; set; } = "";

    // OrganizationPerson gateway (AddPerson, EditPerson, DeletePerson)
    public string OrganizationPersonBundleId { get; set; } = "";
    public string OrganizationPersonUserKey { get; set; } = "";
    public string OrganizationPersonBasicAuth { get; set; } = "";
}
