using System.Text.Json.Serialization;

namespace Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.LegalPersonReview.Shared;

internal sealed class LegalPersonReviewWireRequest
{
    [JsonPropertyName("UserName")]
    public string UserName { get; set; } = "";

    [JsonPropertyName("PassWord")]
    public string PassWord { get; set; } = "";

    [JsonPropertyName("TheCLPLegalPersonReview")]
    public LegalPersonReviewRequest TheCLPLegalPersonReview { get; set; } = new();
}

internal sealed class LegalPersonReviewWireResponse
{
    [JsonPropertyName("Result")]
    public LegalPersonReviewOperationResult? Result { get; set; }

    [JsonPropertyName("TheCLPLegalPersonReview")]
    public LegalPersonReviewResult? TheCLPLegalPersonReview { get; set; }
}

internal sealed class LegalPersonReviewOperationResult
{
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
