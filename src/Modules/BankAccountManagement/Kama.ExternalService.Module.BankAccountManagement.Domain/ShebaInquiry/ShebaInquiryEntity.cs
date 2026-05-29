using Kama.Domain;

namespace Kama.ExternalService.Module.BankAccountManagement.Domain.ShebaInquiry;

public sealed class ShebaInquiryEntity : Entity
{
    public Guid Id { get; set; }
    public string NationalId { get; set; } = string.Empty;
    public string? LegalId { get; set; }
    public string ShebaId { get; set; } = string.Empty;
    public AccountOwnerType AccountOwnerType { get; set; }
    public bool IsValid { get; set; }
    public string? XTraceId { get; set; }
    public int? ErrorCode { get; set; }
    public string? ErrorDescription { get; set; }
    public DateTime InquiryDate { get; set; }
    public DateTime? LastRefreshDate { get; set; }
}

public enum AccountOwnerType
{
    RealPerson = 1,
    LegalPerson = 2
}
