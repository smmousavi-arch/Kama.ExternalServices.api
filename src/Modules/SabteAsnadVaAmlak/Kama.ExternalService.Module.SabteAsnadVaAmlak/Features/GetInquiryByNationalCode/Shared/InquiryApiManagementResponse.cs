using System.Text.Json.Serialization;

namespace Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.GetInquiryByNationalCode.Shared;

internal sealed class GatewayStatus
{
    [JsonPropertyName("statusCode")]
    public int StatusCode { get; set; }

    [JsonPropertyName("message")]
    public string Message { get; set; } = "";
}

internal sealed class GatewayResult<T>
{
    [JsonPropertyName("data")]
    public T? Data { get; set; }

    [JsonPropertyName("status")]
    public GatewayStatus Status { get; set; } = new();
}

internal sealed class GatewayResponse<T>
{
    [JsonPropertyName("result")]
    public GatewayResult<T> Result { get; set; } = new();

    [JsonPropertyName("status")]
    public GatewayStatus Status { get; set; } = new();
}

internal sealed class InquiryData
{
    [JsonPropertyName("TheCCompany")]
    public InquiryCompanyResult? TheCCompany { get; set; }

    [JsonPropertyName("Result")]
    public InquiryOperationResult? Result { get; set; }
}

internal sealed class InquiryOperationResult
{
    [JsonPropertyName("Successful")]
    public bool Successful { get; set; }

    [JsonPropertyName("Message")]
    public string Message { get; set; } = "";

    [JsonPropertyName("Code")]
    public string Code { get; set; } = "";

    [JsonPropertyName("No")]
    public string No { get; set; } = "";

    [JsonPropertyName("Description")]
    public string Description { get; set; } = "";
}

internal sealed class InquiryCompanyResult
{
    [JsonPropertyName("AddressDesc")]
    public string AddressDesc { get; set; } = "";

    [JsonPropertyName("IsBranch")]
    public string IsBranch { get; set; } = "";

    [JsonPropertyName("IssuanceDate")]
    public string IssuanceDate { get; set; } = "";

    [JsonPropertyName("LastChangeDate")]
    public string LastChangeDate { get; set; } = "";

    [JsonPropertyName("Name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("NationalCode")]
    public string NationalCode { get; set; } = "";

    [JsonPropertyName("PostCode")]
    public string PostCode { get; set; } = "";

    [JsonPropertyName("RegisterDate")]
    public string RegisterDate { get; set; } = "";

    [JsonPropertyName("RegisterNumber")]
    public string RegisterNumber { get; set; } = "";

    [JsonPropertyName("TheCICompanyType")]
    public InquiryCompanyTypeResult? TheCICompanyType { get; set; }

    [JsonPropertyName("TheUnit")]
    public InquiryUnitResult? TheUnit { get; set; }

    [JsonPropertyName("TheObjectState")]
    public InquiryObjectStateResult? TheObjectState { get; set; }

    [JsonPropertyName("TheGeoLocation")]
    public InquiryGeoLocationResult? TheGeoLocation { get; set; }

    [JsonPropertyName("TheNAJAUnit")]
    public InquiryNajaUnitResult? TheNAJAUnit { get; set; }
}

internal sealed class InquiryCompanyTypeResult
{
    [JsonPropertyName("Code")]
    public string Code { get; set; } = "";

    [JsonPropertyName("Title")]
    public string Title { get; set; } = "";
}

internal sealed class InquiryUnitResult
{
    [JsonPropertyName("Code")]
    public string Code { get; set; } = "";

    [JsonPropertyName("UnitName")]
    public string UnitName { get; set; } = "";
}

internal sealed class InquiryObjectStateResult
{
    [JsonPropertyName("Code")]
    public string Code { get; set; } = "";

    [JsonPropertyName("StateType")]
    public int? StateType { get; set; }

    [JsonPropertyName("Title")]
    public string Title { get; set; } = "";
}

internal sealed class InquiryGeoLocationResult
{
    [JsonPropertyName("LocationCode")]
    public string LocationCode { get; set; } = "";

    [JsonPropertyName("LocationName")]
    public string LocationName { get; set; } = "";

    [JsonPropertyName("State")]
    public int? State { get; set; }

    [JsonPropertyName("LocationType")]
    public int? LocationType { get; set; }
}

internal sealed class InquiryNajaUnitResult
{
    [JsonPropertyName("Code")]
    public string Code { get; set; } = "";

    [JsonPropertyName("Title")]
    public string Title { get; set; } = "";

    [JsonPropertyName("State")]
    public int? State { get; set; }
}
