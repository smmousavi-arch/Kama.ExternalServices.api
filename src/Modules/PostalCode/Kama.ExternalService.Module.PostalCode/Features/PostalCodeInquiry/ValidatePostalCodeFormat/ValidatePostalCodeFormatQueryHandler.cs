using Kama.Application.Messaging;
using Kama.Domain;

namespace Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.ValidatePostalCodeFormat;

internal sealed class ValidatePostalCodeFormatQueryHandler : IQueryHandler<ValidatePostalCodeFormatQuery, bool>
{
    public Task<Result<bool>> Handle(ValidatePostalCodeFormatQuery request, CancellationToken cancellationToken)
    {
        string postalCode = request.PostalCode.Trim();

        if (postalCode.Length != 10)
        {
            return Task.FromResult(Result.Failure<bool>(new Error("FORMAT_01", "خطای فرمت کدپستی: تعداد کاراکتر کدپستی باید ده رقم باشد", ErrorType.Validation)));
        }

        if (!postalCode.All(char.IsDigit))
        {
            return Task.FromResult(Result.Failure<bool>(new Error("FORMAT_02", "خطای فرمت کدپستی: همه کاراکترهای کدپستی باید اعداد صحیح باشند", ErrorType.Validation)));
        }

        if (postalCode[..5].Contains('0') || postalCode[..5].Contains('2'))
        {
            return Task.FromResult(Result.Failure<bool>(new Error("FORMAT_03", "خطای فرمت کدپستی: در پنج رقم اول کدپستی اعداد 0 و 2 معتبر نمی\u200Cباشند", ErrorType.Validation)));
        }

        if (postalCode[4] == '5')
        {
            return Task.FromResult(Result.Failure<bool>(new Error("FORMAT_04", "خطای فرمت کدپستی: در رقم پنجم کدپستی عدد 5 معتبر نمی\u200Cباشد", ErrorType.Validation)));
        }

        if (postalCode[5] == '0')
        {
            return Task.FromResult(Result.Failure<bool>(new Error("FORMAT_05", "خطای فرمت کدپستی: در رقم ششم کدپستی عدد 0 معتبر نمی\u200Cباشد", ErrorType.Validation)));
        }

        if (postalCode[6..] == "0000")
        {
            return Task.FromResult(Result.Failure<bool>(new Error("FORMAT_06", "خطای فرمت کدپستی: چهار رقم آخر کدپستی نمی\u200Cتواند 0000 باشد", ErrorType.Validation)));
        }

        if (postalCode.Distinct().Count() == 1)
        {
            return Task.FromResult(Result.Failure<bool>(new Error("FORMAT_07", "خطای فرمت کدپستی: کلیه ارقام کدپستی نمی\u200Cتواند تکراری باشد", ErrorType.Validation)));
        }

        return Task.FromResult(Result.Success(true));
    }
}
