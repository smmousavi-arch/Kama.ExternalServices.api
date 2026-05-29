namespace Kama.ExternalService.Module.SabteAsnadVaAmlak.Shared;

internal static class EndpointUrls
{
    public const string GetInquiryByNationalCode = "/api/v1/sabte-asnad-va-amlak/{nationalCode}/inquiry";

    public const string SendItemsInfoForRequestNatinalCode = "/api/v1/sabte-asnad-va-amlak/legal-person-review/request";
    public const string SendItemsInfoForReviewNatinalCode = "/api/v1/sabte-asnad-va-amlak/legal-person-review/review";
    public const string SendItemsInfoForChangeNatinalCode = "/api/v1/sabte-asnad-va-amlak/legal-person-review/change";
    public const string SendItemsInfoForSuspendNatinalCode = "/api/v1/sabte-asnad-va-amlak/legal-person-review/suspend";
    public const string SendItemsInfoForRemoveSuspendNatinalCode = "/api/v1/sabte-asnad-va-amlak/legal-person-review/remove-suspend";
    public const string SendItemsInfoForActiveNatinalCode = "/api/v1/sabte-asnad-va-amlak/legal-person-review/active";
    public const string SendItemsInfoForDeActiveNatinalCode = "/api/v1/sabte-asnad-va-amlak/legal-person-review/de-active";

    public const string IsManager = "/api/v1/sabte-asnad-va-amlak/{nationalCode}/is-manager";
    public const string DocumentFlowChange = "/api/v1/sabte-asnad-va-amlak/document-flow-change";
}
