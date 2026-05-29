using Kama.Domain;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.Shared;

internal interface IPostalCodeService : IHealthCheck
{
    Task<Result<PostalCodeAddress>> GetAddressByPostalCodeAsync(
        string postalCode,
        CancellationToken cancellationToken);

    Task<Result<IReadOnlyList<PostalCodeValidationItem>>> ValidatePostalCodesAsync(
        IEnumerable<string> postalCodes,
        CancellationToken cancellationToken);

    Task<Result<PostalCodePosition>> GetAccuratePositionAsync(
        string postalCode,
        CancellationToken cancellationToken);

    Task<Result<PostalCodeAddressString>> GetAddressStringByPostCodeAsync(
        string postalCode,
        CancellationToken cancellationToken);
}
