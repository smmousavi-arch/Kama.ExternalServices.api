using System.Text.Json.Serialization;

namespace Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.DocumentFlowChange.Shared;

internal sealed class DocumentFlowChangeResult
{
    [JsonPropertyName("Result")]
    public DocumentFlowChangeOperationResult? Result { get; set; }

    [JsonPropertyName("TheReviewList")]
    public List<ReviewListItem>? TheReviewList { get; set; }

    [JsonIgnore]
    public string? XTraceID { get; set; }
}

internal sealed class DocumentFlowChangeOperationResult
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

internal sealed class LegalPersonReviewTypeInfo
{
    [JsonPropertyName("Code")]
    public string? Code { get; set; }

    [JsonPropertyName("State")]
    public int State { get; set; }

    [JsonPropertyName("Title")]
    public string? Title { get; set; }
}

internal sealed class ReviewLegalPersonInfo
{
    [JsonPropertyName("NationalCode")]
    public string? NationalCode { get; set; }

    [JsonPropertyName("PursuitNumber")]
    public string? PursuitNumber { get; set; }

    [JsonPropertyName("TheCLPILegalPersonReviewType")]
    public LegalPersonReviewTypeInfo? TheCLPILegalPersonReviewType { get; set; }
}

internal sealed class ChangeStateRecord
{
    [JsonPropertyName("Id")]
    public string? Id { get; set; }

    [JsonPropertyName("ChnageDateTime")]
    public string? ChnageDateTime { get; set; }

    [JsonPropertyName("GFESUserAccessId")]
    public string? GFESUserAccessId { get; set; }

    [JsonPropertyName("RelatedSystemObjectId")]
    public string? RelatedSystemObjectId { get; set; }

    [JsonPropertyName("RelatedObjectId")]
    public string? RelatedObjectId { get; set; }

    [JsonPropertyName("RelatedFormId")]
    public string? RelatedFormId { get; set; }

    [JsonPropertyName("ThePreviousState")]
    public ChangeState? ThePreviousState { get; set; }

    [JsonPropertyName("TheNextState")]
    public ChangeState? TheNextState { get; set; }
}

internal sealed class ChangeState
{
    [JsonPropertyName("Code")]
    public string? Code { get; set; }

    [JsonPropertyName("Title")]
    public string? Title { get; set; }
}

internal sealed class ReviewListItem
{
    [JsonPropertyName("TheCLPLegalPersonReview")]
    public ReviewLegalPersonInfo? TheCLPLegalPersonReview { get; set; }

    [JsonPropertyName("TheGFESChangeStateHstList")]
    public List<ChangeStateRecord>? TheGFESChangeStateHstList { get; set; }
}
