namespace Kama.ExternalService.Module.CentralBank.ShebaInquiry;

public sealed class ShebaInquiryRequest
{
    /// <summary>
    /// کد ملی
    /// </summary>
    public string NationalCode { get; set; } = string.Empty;

    /// <summary>
    /// شماره شبا
    /// </summary>
    public string ShebaId { get; set; } = string.Empty;
}
