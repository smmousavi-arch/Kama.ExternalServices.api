using Kama.Application.Messaging;
using Kama.ExternalService.Module.SabtAhval.Features.InqueryCompany.Shared;

namespace Kama.ExternalService.Module.SabtAhval.Features.InqueryCompany;

internal sealed record CompanyInformationQuery(string NationalCode) : IQuery<CompanyInformation>;
