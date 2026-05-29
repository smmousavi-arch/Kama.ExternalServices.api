using Kama.Application.Messaging;
using Kama.ExternalService.Module.SabtAhval.Features.InqueryPerson.Shared;

namespace Kama.ExternalService.Module.SabtAhval.Features.InqueryPerson.Information;

internal sealed record InqueryPersonQuery(string NationalCode, DateOnly BirthDate) : IQuery<PersonInformation>;
