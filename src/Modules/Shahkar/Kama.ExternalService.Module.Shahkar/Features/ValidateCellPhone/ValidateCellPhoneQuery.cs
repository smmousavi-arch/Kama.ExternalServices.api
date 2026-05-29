using Kama.Application.Messaging;

namespace Kama.ExternalService.Module.Shahkar.Features.ValidateCellPhone;

internal sealed record ValidateCellPhoneQuery(string NationalCode, string CellPhone) : IQuery;
