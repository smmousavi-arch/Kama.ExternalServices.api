using Microsoft.AspNetCore.Routing;

namespace Kama.Presentation.EndPoints;

public interface IEndpoint
{
    void MapEndpoint(IEndpointRouteBuilder app);
}
