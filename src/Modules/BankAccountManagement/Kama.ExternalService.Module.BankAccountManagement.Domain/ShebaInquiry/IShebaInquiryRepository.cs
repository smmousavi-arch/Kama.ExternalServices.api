using Kama.Domain;

namespace Kama.ExternalService.Module.BankAccountManagement.Domain.ShebaInquiry;

public interface IShebaInquiryRepository
{
    Task<Result<ShebaInquiryEntity>> GetAsync(
        string nationalId,
        string shebaId,
        CancellationToken cancellationToken);

    Task<Result<List<ShebaInquiryEntity>>> GetListAsync(
        List<ShebaInquiryRequest> requests,
        CancellationToken cancellationToken);
}

public sealed class ShebaInquiryRequest
{
    public string NationalId { get; set; } = string.Empty;
    public string ShebaId { get; set; } = string.Empty;
}
