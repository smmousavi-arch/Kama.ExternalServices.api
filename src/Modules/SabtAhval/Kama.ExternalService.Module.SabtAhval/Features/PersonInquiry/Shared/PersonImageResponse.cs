using System.Text.Json.Serialization;

namespace Kama.ExternalService.Module.SabtAhval.Features.PersonInquiry.Shared;

internal sealed class ImageSmartData
{
    [JsonPropertyName("getImageSmartResponse")]
    public ImageSmartWrapper GetImageSmartResponse { get; set; } = new();
}

internal sealed class ImageSmartWrapper
{
    [JsonPropertyName("return")]
    public ImageSmartReturn Return { get; set; } = new();
}

internal sealed class ImageSmartReturn
{
    [JsonPropertyName("image")]
    public byte[] Image { get; set; } = [];

    [JsonPropertyName("message")]
    public string Message { get; set; } = "";
}
