namespace Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.Shared;

internal sealed record PostalCodeValidationItem(string PostalCode, bool IsExist);

internal sealed record PostalCodePosition(string PostalCode, float Lat, float Lon);

internal sealed record PostalCodeAddressString(string PostalCode, string Value);

internal sealed class PostalCodeAddress
{
    public string PostalCode { get; set; } = string.Empty;
    public string ProvinceName { get; set; } = string.Empty;
    public string CityName { get; set; } = string.Empty;
    public string TownName { get; set; } = string.Empty;
    public string DistrictName { get; set; } = string.Empty;
    public string LocalityName { get; set; } = string.Empty;
    public string VillageName { get; set; } = string.Empty;
    public string SubLocality { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string Street2 { get; set; } = string.Empty;
    public string HouseNumber { get; set; } = string.Empty;
    public string BuildingName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Floor { get; set; } = string.Empty;
    public string SideFloor { get; set; } = string.Empty;
    public string LocationName { get; set; } = string.Empty;
    public float Lat { get; set; }
    public float Lon { get; set; }
}
