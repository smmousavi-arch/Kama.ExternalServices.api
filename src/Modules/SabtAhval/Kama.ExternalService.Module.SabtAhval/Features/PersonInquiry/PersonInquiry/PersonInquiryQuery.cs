using Kama.Application.Messaging;
using Kama.ExternalService.Module.SabtAhval.Features.PersonInquiry.Shared;

namespace Kama.ExternalService.Module.SabtAhval.Features.PersonInquiry.Information;

internal sealed record PersonInquiryQuery(string NationalCode, DateOnly BirthDate) : IQuery<PersonInformation>;
