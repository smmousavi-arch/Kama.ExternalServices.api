namespace Kama.ExternalService.Module.Sms.Features.SendSms.ByMagfaProvider.SendSingleMessage;

internal sealed class MagfaSendSmsResponse
{
    public int Status { get; set; }
    public List<MagfaMessageResponse> Messages { get; set; }

    internal sealed class MagfaMessageResponse
    {
        public int Status { get; set; }

        public object UserId { get; set; }

        public string Recipient { get; set; }

        public int? Id { get; set; }

        public int? Parts { get; set; }

        public int? Tariff { get; set; }

        public string Alphabet { get; set; }
    }
}
