namespace Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.LegalPersonReview.Shared;

internal enum State
{
    None = 0,
    فعال = 1,
    غیرفعال = 2
}

internal enum DependentLPType
{
    شعبه = 1,
    نمایندگی_دفتر = 3
}

internal enum SexType
{
    Female = 1,
    Male = 2
}

internal enum YesNo
{
    Yes = 1,
    No = 2
}

internal enum NationalityType
{
    Iranian = 1,
    Foreign = 2
}

internal enum PersonType
{
    NaturalPerson = 1,
    Legal = 2
}

internal enum FileExtension
{
    PDF = 1,
    JPG = 3,
    DOC = 5,
    DOCX = 6,
    GIF = 10,
    JPEG = 11,
    BMP = 12
}

internal enum CSignStatus
{
    نامشخص = 0,
    حق_امضا_ندارد = 4,
    اوراق_بهادار_و_تعهد_آور = 5,
    اوراق_عادی_و_اداری = 6,
    هم_اوراق_بهادار_و_تعهد_آور_و_هم_اوراق_عادی_و_اداری = 7
}
