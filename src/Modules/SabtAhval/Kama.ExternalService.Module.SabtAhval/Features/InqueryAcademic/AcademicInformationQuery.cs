using Kama.Application.Messaging;
using Kama.ExternalService.Module.SabtAhval.Features.InqueryAcademic.Shared;

namespace Kama.ExternalService.Module.SabtAhval.Features.InqueryAcademic;

internal sealed record AcademicInformationQuery(string NationalCode, string TrackingCode) : IQuery<AcademicInformation>;
