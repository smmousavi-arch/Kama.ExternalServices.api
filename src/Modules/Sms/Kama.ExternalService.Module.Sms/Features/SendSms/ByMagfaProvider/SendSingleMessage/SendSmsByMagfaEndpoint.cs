using Kama.ExternalService.Module.Sms.Shared;
using Kama.Presentation.EndPoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Kama.ExternalService.Module.Sms.Features.SendSms.ByMagfaProvider.SendSingleMessage;

internal sealed partial class SendSmsByMagfaEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost($"{EndpointUrls.MagfaSendSms}/{{cellPhone}}", async (
            [FromServices] ISender sender,
            [FromRoute] string cellPhone,
            [FromBody] MagfaSendSmsRequest request) =>
        {
            return await sender.Send(new SendSmsByMagfaCommand(cellPhone, request.Message));
        }).WithTags(EndpointTags.SmsProviders);
    }
}

