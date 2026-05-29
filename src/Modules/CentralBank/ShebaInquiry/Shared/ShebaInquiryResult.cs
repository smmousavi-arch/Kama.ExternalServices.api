namespace Kama.ExternalService.Module.CentralBank.ShebaInquiry.Shared;

public sealed class ShebaInquiryResult
{
    public bool IsValid { get; set; }
    public string? XTraceId { get; set; }
    public int StatusCode { get; set; }
    public string? Message { get; set; }
    public int? ErrorCode { get; set; }
    public string? ErrorDescription { get; set; }
}
