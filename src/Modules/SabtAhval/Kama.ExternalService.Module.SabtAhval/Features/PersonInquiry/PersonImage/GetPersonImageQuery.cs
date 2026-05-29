using Kama.Application.Messaging;

namespace Kama.ExternalService.Module.SabtAhval.Features.PersonInquiry.PersonImage;

internal sealed record GetPersonImageQuery(string NationalCode, string SerialNumber) : IQuery<byte[]>;
