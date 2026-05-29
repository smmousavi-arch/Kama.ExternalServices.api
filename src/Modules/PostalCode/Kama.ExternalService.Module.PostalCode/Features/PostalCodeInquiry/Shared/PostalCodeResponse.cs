using System.Text.Json.Serialization;

namespace Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.Shared;

internal sealed class GnafTokenResponse
{
    [JsonPropertyName("access_token")]
    public string AccessToken { get; set; } = "";
}

internal sealed class PostCodeRequestItem
{
    [JsonPropertyName("ClientRowID")]
    public int ClientRowID { get; set; } = 1;

    [JsonPropertyName("PostCode")]
    public string PostCode { get; set; } = "";
}

internal sealed class PostCodeBatchRequest
{
    [JsonPropertyName("ClientBatchID")]
    public int ClientBatchID { get; set; }

    [JsonPropertyName("PostCodes")]
    public List<PostCodeRequestItem> PostCodes { get; set; } = [];

    [JsonPropertyName("Signature")]
    public string Signature { get; set; } = "";
}

internal sealed class AddressByPostCode
{
    public string Province { get; set; } = "";
    public string TownShip { get; set; } = "";
    public string Zone { get; set; } = "";
    public string Village { get; set; } = "";
    public string LocalityType { get; set; } = "";
    public string LocalityName { get; set; } = "";
    public string SubLocality { get; set; } = "";
    public string Street { get; set; } = "";
    public string Street2 { get; set; } = "";
    public double HouseNumber { get; set; }
    public string Floor { get; set; } = "";
    public string SideFloor { get; set; } = "";
    public string BuildingName { get; set; } = "";
    public string Description { get; set; } = "";
    public int ErrorCode { get; set; }
    public string ErrorMessage { get; set; } = "";
}

internal sealed class AddressByPostCodeResponseItem
{
    public int ClientRowID { get; set; }
    public string Postcode { get; set; } = "";
    public bool Succ { get; set; }
    public AddressByPostCode Result { get; set; } = new();
}

internal sealed class AddressByPostCodeResponse
{
    public int ResCode { get; set; }
    public string ResMsg { get; set; } = "";
    public List<AddressByPostCodeResponseItem> Data { get; set; } = [];
}

internal sealed class AccuratePosition
{
    public float Lat { get; set; }
    public float Lon { get; set; }
}

internal sealed class AccuratePositionResponseItem
{
    public int ClientRowID { get; set; }
    public string Postcode { get; set; } = "";
    public bool Succ { get; set; }
    public AccuratePosition Result { get; set; } = new();
}

internal sealed class AccuratePositionResponse
{
    public int ResCode { get; set; }
    public string ResMsg { get; set; } = "";
    public List<AccuratePositionResponseItem> Data { get; set; } = [];
}

internal sealed class AddressStringByPostcode
{
    public string Value { get; set; } = "";
}

internal sealed class AddressStringByPostcodeResponseItem
{
    public int ClientRowID { get; set; }
    public string Postcode { get; set; } = "";
    public bool Succ { get; set; }
    public AddressStringByPostcode Result { get; set; } = new();
}

internal sealed class AddressStringByPostcodeResponse
{
    public int ResCode { get; set; }
    public string ResMsg { get; set; } = "";
    public List<AddressStringByPostcodeResponseItem> Data { get; set; } = [];
}

internal sealed class ApiGatewayResult<T>
{
    [JsonPropertyName("data")]
    public T Data { get; set; } = default!;
}

internal sealed class ApiGatewayResponse<T>
{
    [JsonPropertyName("result")]
    public ApiGatewayResult<T> Result { get; set; } = new();
}
