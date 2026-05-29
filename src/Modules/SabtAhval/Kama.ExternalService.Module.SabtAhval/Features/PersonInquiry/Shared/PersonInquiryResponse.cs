using System.Text.Json.Serialization;

namespace Kama.ExternalService.Module.SabtAhval.Features.PersonInquiry.Shared;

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
    public T Data { get; set; }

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

internal sealed class Estelam3TData
{
    [JsonPropertyName("getEstelam3TResponse")]
    public Estelam3TWrapper GetEstelam3TResponse { get; set; } = new();
}

internal sealed class Estelam3TWrapper
{
    [JsonPropertyName("return")]
    public Estelam3TReturn Return { get; set; } = new();
}

internal sealed class Estelam3TReturn
{
    [JsonPropertyName("estelam3TPersonInfoResult")]
    public Estelam3TPersonInfo? Estelam3TPersonInfoResult { get; set; }

    [JsonPropertyName("serviceStatus")]
    public List<Estelam3TServiceStatus> ServiceStatus { get; set; } = [];
}

internal sealed class Estelam3TPersonInfo
{
    [JsonPropertyName("nin")]
    public string Nin { get; set; } = "";

    [JsonPropertyName("name")]
    public byte[] Name { get; set; } = [];

    [JsonPropertyName("family")]
    public byte[] Family { get; set; } = [];

    [JsonPropertyName("fatherName")]
    public byte[] FatherName { get; set; } = [];

    [JsonPropertyName("officeName")]
    public byte[] OfficeName { get; set; } = [];

    [JsonPropertyName("gender")]
    public string Gender { get; set; } = "";

    [JsonPropertyName("deathStatus")]
    public List<string> DeathStatus { get; set; } = [];

    [JsonPropertyName("shenasnameNo")]
    public string ShenasnameNo { get; set; } = "";

    [JsonPropertyName("shenasnameSerial")]
    public string ShenasnameSerial { get; set; } = "";

    [JsonPropertyName("birthDate")]
    public string BirthDate { get; set; } = "";
}

internal sealed class Estelam3TServiceStatus
{
    [JsonPropertyName("message")]
    public string Message { get; set; } = "";
}
