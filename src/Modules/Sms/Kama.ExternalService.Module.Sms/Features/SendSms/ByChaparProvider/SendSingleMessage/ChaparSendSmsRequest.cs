using Kama.ExternalService.Module.Sms.Features.SendSms.ByChaparProvider.Shared;

namespace Kama.ExternalService.Module.Sms.Features.SendSms.ByChaparProvider.SendSingleMessage;

internal sealed class ChaparSendSmsRequest
{
    public string NationalCode { get; set; }
    public ChaparRequestType RequestType { get; set; }
    public string Message { get; set; }
}
