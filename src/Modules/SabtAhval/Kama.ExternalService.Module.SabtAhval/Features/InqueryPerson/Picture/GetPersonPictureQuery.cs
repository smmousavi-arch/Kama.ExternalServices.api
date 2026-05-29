using Kama.Application.Messaging;

namespace Kama.ExternalService.Module.SabtAhval.Features.InqueryPerson.Picture;

internal sealed record GetPersonPictureQuery(string NationalCode, string SerialNumber) : IQuery<byte[]>;
