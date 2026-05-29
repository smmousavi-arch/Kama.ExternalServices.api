namespace Kama.ExternalService.Module.SabtAhval.Features.InqueryCompany.Shared;

internal static class CompanyDataExtensions
{
    public static CompanyInformation ToCompanyInformation(this CompanyData source)
    {
        if (source is null)
        {
            return null;
        }

        return new CompanyInformation
        {
            ActivityEndDate = source.ActivityEndDate,
            AddressDesc = source.AddressDesc,
            CreateDateTime = source.CreateDateTime,
            EmaiLAddress = source.EmaiLAddress,
            FaxNumber = source.FaxNumber,
            FixPhoneNumber = source.FixPhoneNumber,
            Name = source.Name,
            NationalCode = source.NationalCode,
            PostCode = source.PostCode,
            RegisterDate = source.RegisterDate,
            RegisterNumber = source.RegisterNumber,
            SMSNumber = source.SMSNumber,
            WebAddress = source.WebAddress,
            IssuanceDate = source.IssuanceDate,
            TheCICompanyType = source.TheCICompanyType,
            TheNAJAUnit = source.TheNAJAUnit,
            TheGeoLocation = source.TheGeoLocation,
            TheObjectState = source.TheObjectState,
            TheUnit = source.TheUnit
        };
    }
}
