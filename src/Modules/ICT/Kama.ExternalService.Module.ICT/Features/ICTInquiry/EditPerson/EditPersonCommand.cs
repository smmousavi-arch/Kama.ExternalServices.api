using Kama.Application.Messaging;
using Kama.ExternalService.Module.ICT.Features.ICTInquiry.Shared;

namespace Kama.ExternalService.Module.ICT.Features.ICTInquiry.EditPerson;

internal sealed record EditPersonCommand(
    long Code,
    string FirstName,
    string LastName,
    string? PostTitle) : ICommand<IctAddPersonResult>;
