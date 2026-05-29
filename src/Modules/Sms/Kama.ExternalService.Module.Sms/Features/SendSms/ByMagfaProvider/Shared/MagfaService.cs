using Flurl;
using Flurl.Http;
using Kama.Domain;
using Kama.ExternalService.Module.Sms.Features.SendSms.ByMagfaProvider.SendSingleMessage;
using MassTransit;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Kama.ExternalService.Module.Sms.Features.SendSms.ByMagfaProvider.Shared;



internal static class MagfaAuth
{
    internal static IFlurlRequest WithMagfaAuth(this IFlurlRequest flurlRequest, IOptionsMonitor<MagfaOptions> magfaOptions)
    {
        string username = $"{magfaOptions.CurrentValue.Username}/{magfaOptions.CurrentValue.Domain}";

        return flurlRequest.WithBasicAuth(username, magfaOptions.CurrentValue.Password);
    }
}

internal sealed partial class MagfaService(
    ILogger<MagfaService> logger,
    IOptionsMonitor<MagfaOptions> magfaOptions) : IMagfaService
{
    public async Task<Result> SendAsync(
        List<string> cellPhones,
        List<string> messages,
        CancellationToken cancellationToken)
    {

        IFlurlResponse response = await magfaOptions.CurrentValue.Host
            .AppendPathSegment("send")
            .WithHeader("cache-control", "no-cache")
            .WithMagfaAuth(magfaOptions)
            .PostJsonAsync(new
            {
                senders = new List<string>
                {
                    magfaOptions.CurrentValue.SenderNumber
                },
                messages,
                recipients = cellPhones
            }, cancellationToken: cancellationToken);

        MagfaSendSmsResponse result = await response.GetJsonAsync<MagfaSendSmsResponse>();

        if (result.Status > 0)
        {
            string errorMessage = TranslateErrorMessageWithStatusCode(result.Status);
            return Result.Failure(Error.Validation("-1", errorMessage));
        }

        if (result.Messages.Any() && result.Messages[0].Status > 0)
        {
            string errorMessage = TranslateErrorMessageWithStatusCode(result.Messages[0].Status);
            return Result.Failure(Error.Validation("-1", errorMessage));
        }

        return Result.Success();
    }


    private static string TranslateErrorMessageWithStatusCode(int status) => status switch
    {
        1 => "شماره گیرنده نادرست است.",
        2 => "شماره فرستنده نادرست است.",
        3 => """پارامتر encoding نامعتبر است. صحت و هم‌خوانی متن پیامک با encoding انتخابی را بررسی کنید.""",
        4 => "پارامتر mclass نامعتبر است.",
        6 => "پارامتر UDH نامعتبر است.",
        8 => "زمان ارسال پیامک، خارج از بازه مجاز ارسال پیامک تبلیغاتی (۷ الی ۲۲) است.",
        13 => "محتویات پیامک (ترکیب UDH و متن) خالی است. دوباره بررسی کنید.",
        14 => "مانده اعتبار ریالی برای ارسال پیامک کافی نیست.",
        15 => "سرور در حال رفع ایراد داخلی است. لطفاً دوباره تلاش کنید.",
        16 => "حساب غیرفعال است. لطفاً با واحد فروش تماس بگیرید.",
        17 => "حساب منقضی شده است. لطفاً با واحد فروش تماس بگیرید.",
        18 => "نام کاربری یا کلمه عبور نامعتبر است.",
        19 => "درخواست معتبر نیست. ترکیب نام کاربری، رمز عبور و دامنه را بررسی کنید.",
        20 => "شماره فرستنده به حساب تعلق ندارد.",
        22 => "این سرویس برای حساب فعال نشده است.",
        23 => "در حال حاضر امکان پردازش درخواست جدید وجود ندارد. لطفاً دوباره تلاش کنید.",
        24 => "شناسه پیامک معتبر نیست یا بیش از یک روز از ارسال آن گذشته است.",
        25 => "نام متد درخواستی معتبر نیست.",
        27 => "شماره گیرنده در لیست سیاه اپراتور قرار دارد.",
        28 => """شماره گیرنده بر اساس پیش ‌شماره در حال حاضر در مگفا مسدود است.""",
        29 => "آدرس IP مبدا اجازه دسترسی به سرویس را ندارد.",
        30 => """تعداد بخش‌های پیامک بیش از حد مجاز استاندارد (۲۶۵ عدد) است.""",
        31 => "فرمت JSON ارسالی صحیح نیست.",
        33 => "مشترک دریافت پیامک از این سرشماره را مسدود کرده است (لغو ۱۱).",
        34 => """اطلاعات تأیید‌شده برای این شماره وجود ندارد.""",
        35 => "کاراکتر نامعتبر در متن پیامک وجود دارد.",
        101 => "طول آرایه messageBodies با طول آرایه گیرندگان تطابق ندارد.",
        102 => "طول آرایه messageClass با طول آرایه گیرندگان تطابق ندارد.",
        103 => "طول آرایه senderNumbers با طول آرایه گیرندگان تطابق ندارد.",
        104 => "طول آرایه udhs با طول آرایه گیرندگان تطابق ندارد.",
        105 => "طول آرایه priorities با طول آرایه گیرندگان تطابق ندارد.",
        106 => "آرایه گیرندگان خالی است.",
        107 => "تعداد گیرندگان بیش از حد مجاز است.",
        108 => "آرایه فرستندگان خالی است.",
        109 => "طول آرایه encoding با طول آرایه گیرندگان تطابق ندارد.",
        110 => "طول آرایه checkingMessageIds با طول آرایه گیرندگان تطابق ندارد.",
        _ => "خطای ناشناخته. لطفاً وضعیت را بررسی کنید یا با پشتیبانی تماس بگیرید."
    };

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            await magfaOptions.CurrentValue.Host.GetAsync(cancellationToken: cancellationToken);
            return HealthCheckResult.Healthy();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in magfa health check");
            return HealthCheckResult.Unhealthy();
        }
    }
}

