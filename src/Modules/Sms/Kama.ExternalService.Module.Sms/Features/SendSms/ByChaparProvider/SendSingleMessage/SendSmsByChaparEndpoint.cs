using Kama.ExternalService.Module.Sms.Shared;
using Kama.Presentation.EndPoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Kama.ExternalService.Module.Sms.Features.SendSms.ByChaparProvider.SendSingleMessage;

internal sealed partial class SendSmsByChaparEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(EndpointUrls.ChaparSendSms, async (
            [FromServices] ISender sender,
            [FromBody] ChaparSendSmsRequest request) =>
        {
            return await sender.Send(new SendSmsByChaparCommand(
                request.NationalCode,
                request.RequestType,
                request.Message));
        }).WithTags(EndpointTags.SmsProviders);
    }
}
