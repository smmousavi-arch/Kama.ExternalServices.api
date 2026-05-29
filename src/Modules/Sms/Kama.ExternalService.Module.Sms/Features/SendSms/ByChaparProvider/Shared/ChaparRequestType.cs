namespace Kama.ExternalService.Module.Sms.Features.SendSms.ByChaparProvider.Shared;

internal enum ChaparRequestType : byte
{
    شماره = 0,
    کد_ملی = 1,
    کد_اختصاصی_گذرنامه = 2,
    کارت_آزمایش = 3,
    کارت_پناهندگی = 4,
    کارت_هویتی = 5,
    شناسه_ملی = 6,
    شماره_فراگیر_گذرنامه = 7
}
