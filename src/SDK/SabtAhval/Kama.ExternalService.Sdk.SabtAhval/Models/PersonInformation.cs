namespace Kama.ExternalService.Sdk.SabtAhval.Models;

/// <summary>Personal information returned from SabtAhval inquiry.</summary>
public sealed class PersonInformation
{
    public string NationalCode { get; init; } = "";
    public string FirstName { get; init; } = "";
    public string LastName { get; init; } = "";
    public string FatherName { get; init; } = "";
    public string BCNumber { get; init; } = "";
    public int Gender { get; init; }
    public bool IsDead { get; init; }
    public string BirthDateJalali { get; init; } = "";
    public string SerialNumber { get; init; } = "";
}
