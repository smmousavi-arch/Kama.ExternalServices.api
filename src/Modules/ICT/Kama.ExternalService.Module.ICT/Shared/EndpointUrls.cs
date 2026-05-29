namespace Kama.ExternalService.Module.ICT.Shared;

internal static class EndpointUrls
{
    internal const string GetExcelLink = "/api/v1/ict/excel-link";
    internal const string GetParticipateDaily = "/api/v1/ict/participate-daily";
    internal const string GetParticipateDailyFromGateway = "/api/v1/ict/participate-daily/gateway";
    internal const string AddPerson = "/api/v1/ict/persons";
    internal const string EditPerson = "/api/v1/ict/persons/{code}";
    internal const string DeletePerson = "/api/v1/ict/persons/{code}";
}
