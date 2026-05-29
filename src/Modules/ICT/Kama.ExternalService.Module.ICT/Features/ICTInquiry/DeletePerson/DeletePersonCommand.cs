using Kama.Application.Messaging;

namespace Kama.ExternalService.Module.ICT.Features.ICTInquiry.DeletePerson;

internal sealed record DeletePersonCommand(string Code) : ICommand;
