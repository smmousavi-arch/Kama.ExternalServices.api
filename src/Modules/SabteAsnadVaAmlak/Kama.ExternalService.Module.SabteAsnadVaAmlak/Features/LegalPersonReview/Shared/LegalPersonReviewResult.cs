namespace Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.LegalPersonReview.Shared;

internal sealed class LegalPersonReviewResult
{
    public string? PursuitNumber { get; set; }
    public LegalPersonInfo? TheCLPLegalPerson { get; set; }
    public string? XTraceID { get; set; }
}

internal sealed class LegalPersonInfo
{
    public string NationalCode { get; set; } = "";
}
