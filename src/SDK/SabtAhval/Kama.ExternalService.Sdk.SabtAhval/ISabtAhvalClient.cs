using Kama.ExternalService.Sdk.SabtAhval.Models;

namespace Kama.ExternalService.Sdk.SabtAhval;

/// <summary>Client for the SabtAhval (civil registration) person inquiry service.</summary>
public interface ISabtAhvalClient
{
    /// <summary>Retrieves personal information by national code and birth date.</summary>
    Task<SabtAhvalResponse<PersonInformation>> GetPersonInformationAsync(
        string nationalCode,
        DateOnly birthDate,
        CancellationToken cancellationToken = default);

    /// <summary>Retrieves the person's ID card image as raw bytes.</summary>
    Task<SabtAhvalResponse<byte[]>> GetPersonImageAsync(
        string nationalCode,
        string serialNumber,
        CancellationToken cancellationToken = default);
}
