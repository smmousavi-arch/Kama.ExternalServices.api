namespace Kama.ExternalService.Module.CentralBank.ShebaInquiry;

public sealed class ShebaInquiryResponse
{
    /// <summary>
    /// وضعیت اینکه آیا شماره شبا متعلق به فرد است یا خیر
    /// </summary>
    public bool IsValid { get; set; }

    /// <summary>
    /// کد پیگیری
    /// </summary>
    public string? XTraceId { get; set; }

    /// <summary>
    /// وضعیت
    /// </summary>
    public int StatusCode { get; set; }

    /// <summary>
    /// پیغام خطا
    /// </summary>
    public string? Message { get; set; }

    /// <summary>
    /// کد خطا
    /// </summary>
    public int? ErrorCode { get; set; }

    /// <summary>
    /// متن خطا
    /// </summary>
    public string? ErrorDescription { get; set; }
}
