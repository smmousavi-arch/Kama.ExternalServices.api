namespace Kama.ExternalService.Module.SabtAhval.Features.InqueryCompany.Shared;

internal sealed class CompanyServiceResponse
{
    public CompanyResultData Result { get; set; }
    public CompanyStatusInfo Status { get; set; }
}

internal sealed class CompanyResultData
{
    public CompanyDataContent Data { get; set; }
    public CompanyStatusInfo Status { get; set; }
}

internal sealed class CompanyDataContent
{
    public CompanyServiceResult Result { get; set; }
    public CompanyData TheCCompany { get; set; }
}

internal sealed class CompanyServiceResult
{
    public bool Successful { get; set; }
    public string Message { get; set; }
    public string No { get; set; }
    public string Description { get; set; }
    public string Code { get; set; }
}

internal sealed class CompanyData
{
    public string ActivityEndDate { get; set; }
    public string AddressDesc { get; set; }
    public string CreateDateTime { get; set; }
    public string EmaiLAddress { get; set; }
    public string FaxNumber { get; set; }
    public string FixPhoneNumber { get; set; }
    public string Name { get; set; }
    public string NationalCode { get; set; }
    public string PostCode { get; set; }
    public string RegisterDate { get; set; }
    public string RegisterNumber { get; set; }
    public string SMSNumber { get; set; }
    public CICompanyType TheCICompanyType { get; set; }
    public NajaUnit TheNAJAUnit { get; set; }
    public GeoLocation TheGeoLocation { get; set; }
    public ObjectState TheObjectState { get; set; }
    public Unit TheUnit { get; set; }
    public string WebAddress { get; set; }
    public string IssuanceDate { get; set; }
}

internal sealed class CompanyStatusInfo
{
    public int StatusCode { get; set; }
    public string Message { get; set; }
}
