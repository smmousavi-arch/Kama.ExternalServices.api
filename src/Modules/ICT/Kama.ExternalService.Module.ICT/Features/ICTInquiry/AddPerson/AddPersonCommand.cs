using Kama.Application.Messaging;
using Kama.ExternalService.Module.ICT.Features.ICTInquiry.Shared;

namespace Kama.ExternalService.Module.ICT.Features.ICTInquiry.AddPerson;

internal sealed record AddPersonCommand(
    Guid Id,
    string FirstName,
    string LastName,
    string NationalCode,
    long Code,
    string OrganName,
    string OrganCode,
    string? PostTitle) : ICommand<IctAddPersonResult>;
