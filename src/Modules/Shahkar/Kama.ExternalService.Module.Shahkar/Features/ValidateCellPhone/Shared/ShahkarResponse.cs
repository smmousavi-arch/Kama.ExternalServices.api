namespace Kama.ExternalService.Module.Shahkar.Features.ValidateCellPhone.Shared;

internal sealed class InquiryCellPhoneData
{
    public string Result { get; set; }
    public string RequestId { get; set; }
    public int Response { get; set; }
    public string Comment { get; set; }
}

internal sealed class InquiryCellPhoneResult
{
    public InquiryCellPhoneData Data { get; set; }
    public InquiryCellPhoneStatus Status { get; set; }
}

internal sealed class InquiryCellPhoneResponse
{
    public InquiryCellPhoneResult Result { get; set; }
    public InquiryCellPhoneStatus Status { get; set; }
}

internal sealed class InquiryCellPhoneStatus
{
    public int StatusCode { get; set; }
    public string Message { get; set; }
}
