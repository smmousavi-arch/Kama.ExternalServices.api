using Kama.ExternalService.Module.BankAccountManagement.Domain.ShebaInquiry;

namespace Kama.ExternalService.Module.BankAccountManagement.Application.ShebaInquiry;

public sealed class ShebaInquiryResponse
{
    public string NationalId { get; set; } = string.Empty;
    public string ShebaId { get; set; } = string.Empty;
    public bool IsValid { get; set; }
    public bool IsProcessed { get; set; } = true;
    public string? XTraceId { get; set; }
    public int? ErrorCode { get; set; }
    public string? ErrorDescription { get; set; }
    public List<string> ValidationErrors { get; set; } = [];
    public DateTime InquiryDate { get; set; }
    public bool IsFromCache { get; set; }

    public static ShebaInquiryResponse FromEntity(ShebaInquiryEntity entity, bool isFromCache = false)
    {
        return new ShebaInquiryResponse
        {
            NationalId = entity.NationalId,
            ShebaId = entity.ShebaId,
            IsValid = entity.IsValid,
            IsProcessed = true,
            XTraceId = entity.XTraceId,
            ErrorCode = entity.ErrorCode,
            ErrorDescription = entity.ErrorDescription,
            InquiryDate = entity.InquiryDate,
            IsFromCache = isFromCache
        };
    }

    public static ShebaInquiryResponse FromValidationError(string nationalId, string shebaId, List<string> errors)
    {
        return new ShebaInquiryResponse
        {
            NationalId = nationalId,
            ShebaId = shebaId,
            IsValid = false,
            IsProcessed = false,
            ValidationErrors = errors,
            InquiryDate = DateTime.UtcNow
        };
    }
}
