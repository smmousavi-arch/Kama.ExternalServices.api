using System.Text.Json.Serialization;

namespace Kama.ExternalService.Module.BonyadShahid.Features.Inquiry.Shared;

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

internal sealed class SacrificialRootData
{
    [JsonPropertyName("GetIsgrInfoResponse")]
    public IsgrInfoResponseWrapper GetIsgrInfoResponse { get; set; } = new();
}

internal sealed class IsgrInfoResponseWrapper
{
    [JsonPropertyName("GetIsgrInfoResult")]
    public IsgrInfoResult? GetIsgrInfoResult { get; set; }
}

internal sealed class IsgrInfoResult
{
    [JsonPropertyName("isError")]
    public bool IsError { get; set; }

    [JsonPropertyName("errorCode")]
    public string ErrorCode { get; set; } = "";

    [JsonPropertyName("message")]
    public string Message { get; set; } = "";

    [JsonPropertyName("applicantId")]
    public string ApplicantId { get; set; } = "";

    [JsonPropertyName("isAsr")]
    public bool IsAsr { get; set; }

    [JsonPropertyName("isAsrChild")]
    public bool IsAsrChild { get; set; }

    [JsonPropertyName("isAsrParent")]
    public bool IsAsrParent { get; set; }

    [JsonPropertyName("isAsrSibling")]
    public bool IsAsrSibling { get; set; }

    [JsonPropertyName("isAsrSpouse")]
    public bool IsAsrSpouse { get; set; }

    [JsonPropertyName("captivityDurationDays")]
    public List<int> CaptivityDurationDays { get; set; } = [];

    [JsonPropertyName("parentCaptivityDurationDays")]
    public List<int> ParentCaptivityDurationDays { get; set; } = [];

    [JsonPropertyName("spouseCaptivityDurationDays")]
    public List<int> SpouseCaptivityDurationDays { get; set; } = [];

    [JsonPropertyName("isAzd")]
    public bool IsAzd { get; set; }

    [JsonPropertyName("isAzdChild")]
    public bool IsAzdChild { get; set; }

    [JsonPropertyName("isAzdSpouse")]
    public bool IsAzdSpouse { get; set; }

    [JsonPropertyName("isJbz")]
    public bool IsJbz { get; set; }

    [JsonPropertyName("isJbzChild")]
    public bool IsJbzChild { get; set; }

    [JsonPropertyName("isJbzSpouse")]
    public bool IsJbzSpouse { get; set; }

    [JsonPropertyName("jbzPercent")]
    public byte JbzPercent { get; set; }

    [JsonPropertyName("parentJbzPercent")]
    public byte ParentJbzPercent { get; set; }

    [JsonPropertyName("spouseJbzPercent")]
    public byte SpouseJbzPercent { get; set; }

    [JsonPropertyName("isMfq")]
    public bool IsMfq { get; set; }

    [JsonPropertyName("isMfqChild")]
    public bool IsMfqChild { get; set; }

    [JsonPropertyName("isMfqParent")]
    public bool IsMfqParent { get; set; }

    [JsonPropertyName("isMfqSibling")]
    public bool IsMfqSibling { get; set; }

    [JsonPropertyName("isMfqSpouse")]
    public bool IsMfqSpouse { get; set; }

    [JsonPropertyName("isShd")]
    public bool IsShd { get; set; }

    [JsonPropertyName("isShdChild")]
    public bool IsShdChild { get; set; }

    [JsonPropertyName("isShdParent")]
    public bool IsShdParent { get; set; }

    [JsonPropertyName("isShdRelated")]
    public bool IsShdRelated { get; set; }

    [JsonPropertyName("isShdSibling")]
    public bool IsShdSibling { get; set; }

    [JsonPropertyName("isShdSpouse")]
    public bool IsShdSpouse { get; set; }
}
