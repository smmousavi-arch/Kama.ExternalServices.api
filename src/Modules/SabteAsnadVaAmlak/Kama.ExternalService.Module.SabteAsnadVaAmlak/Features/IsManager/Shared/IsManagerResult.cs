using System.Text.Json.Serialization;

namespace Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.IsManager.Shared;

internal enum IsManagerStatus : byte
{
    نامشخص = 0,
    بله = 1,
    خیر = 2
}

internal sealed class IsManagerResult
{
    public IsManagerStatus IsManager { get; set; }
    public string? XTraceID { get; set; }
}

internal sealed class IsManagerWireResponse
{
    [JsonPropertyName("Result")]
    public IsManagerWireResult? Result { get; set; }

    [JsonPropertyName("IsManagerInOtherCompany")]
    public IsManagerStatus IsManagerInOtherCompany { get; set; }
}

internal sealed class IsManagerWireResult
{
    [JsonPropertyName("ApplicationName")]
    public string? ApplicationName { get; set; }

    [JsonPropertyName("AllowToShow2Applicant")]
    public bool AllowToShow2Applicant { get; set; }

    [JsonPropertyName("Successful")]
    public bool Successful { get; set; }

    [JsonPropertyName("Message")]
    public string? Message { get; set; }

    [JsonPropertyName("No")]
    public string? No { get; set; }

    [JsonPropertyName("Description")]
    public string? Description { get; set; }

    [JsonPropertyName("Code")]
    public string? Code { get; set; }
}
