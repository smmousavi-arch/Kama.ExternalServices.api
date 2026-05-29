using Kama.ExternalService.Module.Sms.Shared;
using Kama.Presentation.EndPoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Kama.ExternalService.Module.Sms.Features.SendSms.ByTalirkouProvider.SendSingleMessage;

internal sealed partial class SendSmsByTalirkouEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost($"{EndpointUrls.TalirkouSendSms}/{{cellPhone}}", async (
            [FromServices] ISender sender,
            [FromRoute] string cellPhone,
            [FromBody] TalirkouSendSmsRequest request) =>
        {
            return await sender.Send(new SendSmsByTalirkouCommand(cellPhone, request.Message));
        }).WithTags(EndpointTags.SmsProviders);
    }
}
