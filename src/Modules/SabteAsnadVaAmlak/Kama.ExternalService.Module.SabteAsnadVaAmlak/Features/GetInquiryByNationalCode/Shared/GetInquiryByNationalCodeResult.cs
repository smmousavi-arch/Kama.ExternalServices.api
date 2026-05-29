namespace Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.GetInquiryByNationalCode.Shared;

internal sealed class GetInquiryByNationalCodeResult
{
    public string NationalCode { get; set; } = "";
    public string Name { get; set; } = "";
    public string AddressDesc { get; set; } = "";
    public string EstablishmentDate { get; set; } = "";
    public string FollowUpNo { get; set; } = "";
    public bool IsBankRupt { get; set; }
    public bool IsBranch { get; set; }
    public bool IsBreakup { get; set; }
    public bool IsSettle { get; set; }
    public bool IsSuspention { get; set; }
    public bool IsTaxRestricted { get; set; }
    public string LastChangeDate { get; set; } = "";
    public string PostCode { get; set; } = "";
    public string RegisterDate { get; set; } = "";
    public string IssuanceDate { get; set; } = "";
    public string RegisterNumber { get; set; } = "";
    public string State { get; set; } = "";
    public string LegalPersonType { get; set; } = "";
    public string RegisterUnit { get; set; } = "";
    public string Residency { get; set; } = "";
    public string BreakupDate { get; set; } = "";
    public string SettleDate { get; set; } = "";
    public CompanyTypeInfo? TheCICompanyType { get; set; }
    public RegisterUnitInfo? TheUnit { get; set; }
    public ObjectStateInfo? TheObjectState { get; set; }
    public GeoLocationInfo? TheGeoLocation { get; set; }
    public NajaUnitInfo? TheNAJAUnit { get; set; }
}

internal sealed class CompanyTypeInfo
{
    public string Code { get; set; } = "";
    public string Title { get; set; } = "";
}

internal sealed class RegisterUnitInfo
{
    public string Code { get; set; } = "";
    public string UnitName { get; set; } = "";
}

internal sealed class ObjectStateInfo
{
    public string Code { get; set; } = "";
    public int? StateType { get; set; }
    public string Title { get; set; } = "";
}

internal sealed class GeoLocationInfo
{
    public string LocationCode { get; set; } = "";
    public string LocationName { get; set; } = "";
    public int? State { get; set; }
    public int? LocationType { get; set; }
}

internal sealed class NajaUnitInfo
{
    public string Code { get; set; } = "";
    public string Title { get; set; } = "";
    public int? State { get; set; }
}
