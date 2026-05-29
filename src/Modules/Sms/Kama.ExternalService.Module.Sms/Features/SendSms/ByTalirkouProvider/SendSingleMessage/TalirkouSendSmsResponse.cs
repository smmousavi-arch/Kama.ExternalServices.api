namespace Kama.ExternalService.Module.Sms.Features.SendSms.ByTalirkouProvider.SendSingleMessage;

internal sealed class TalirkouSendSmsResponse
{
    public TalirkouResult Result { get; set; } = new();
    public TalirkouStatus Status { get; set; } = new();

    internal sealed class TalirkouResult
    {
        public TalirkouData Data { get; set; } = new();
        public TalirkouStatus Status { get; set; } = new();
    }

    internal sealed class TalirkouData
    {
        public bool Result { get; set; }
        public List<string> List { get; set; } = [];
    }

    internal sealed class TalirkouStatus
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
