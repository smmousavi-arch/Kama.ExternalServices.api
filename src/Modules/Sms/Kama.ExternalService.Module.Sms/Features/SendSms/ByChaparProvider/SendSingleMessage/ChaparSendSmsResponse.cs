using System.Text.Json.Serialization;

namespace Kama.ExternalService.Module.Sms.Features.SendSms.ByChaparProvider.Shared;

internal sealed class ChaparSendSmsResponse
{
    [JsonPropertyName("status_code")]
    public int StatusCode { get; set; }

    [JsonPropertyName("message_fa")]
    public string? MessageFa { get; set; }

    [JsonPropertyName("message_en")]
    public string? MessageEn { get; set; }

    [JsonPropertyName("entries")]
    public ChaparSendSmsEntries? Entries { get; set; }

    internal sealed class ChaparSendSmsEntries
    {
        [JsonPropertyName("RefID")]
        public string? RefId { get; set; }

        [JsonPropertyName("request_id")]
        public string? RequestId { get; set; }

        [JsonPropertyName("total")]
        public int Total { get; set; }

        [JsonPropertyName("delivered")]
        public int Delivered { get; set; }
    }
}
