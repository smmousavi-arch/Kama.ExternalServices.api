namespace Kama.ExternalService.Module.SabtAhval.Features.InqueryCompany.Shared;

internal sealed class CompanyInformation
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

internal sealed class CICompanyType
{
    public string Code { get; set; }
    public int State { get; set; }
    public string Title { get; set; }
}

internal sealed class NajaUnit
{
    public string Code { get; set; }
    public int State { get; set; }
    public string UnitName { get; set; }
}

internal sealed class GeoLocation
{
    public int State { get; set; }
    public string LocationCode { get; set; }
    public string LocationName { get; set; }
    public int LocationType { get; set; }
}

internal sealed class ObjectState
{
    public string Code { get; set; }
    public int StateType { get; set; }
    public string Title { get; set; }
}

internal sealed class Unit
{
    public string Code { get; set; }
    public int State { get; set; }
    public string UnitName { get; set; }
}
