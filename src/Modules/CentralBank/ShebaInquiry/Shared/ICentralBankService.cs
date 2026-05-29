using Kama.Domain;

namespace Kama.ExternalService.Module.CentralBank.ShebaInquiry.Shared;

public interface ICentralBankService
{
    Task<Result<ShebaInquiryResult>> CustomerHasShebaIdAsync(
        AccountOwnerType accountOwnerType,
        string nationalId,
        string? legalId,
        string shebaId,
        CancellationToken cancellationToken);
}
