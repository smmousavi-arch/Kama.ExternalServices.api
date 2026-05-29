using System.Data;
using Kama.ExternalService.Module.ICT.Features.ICTInquiry.Shared;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Kama.ExternalService.Module.ICT.Shared;

public static class IctModule
{
    public static IServiceCollection AddICTModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<IctOptions>(configuration.GetSection(IctOptions.SectionName));
        services.AddOptionsWithValidateOnStart<IctOptions>(IctOptions.SectionName);

        IctOptions? config = configuration.GetSection(IctOptions.SectionName).Get<IctOptions>();
        if (config is null)
        {
            throw new NoNullAllowedException("ICT config is null");
        }

        services.AddScoped<IIctService, IctApiManagementService>();
        services.AddHealthChecks().AddCheck<IctApiManagementService>("ICTService", tags: ["ready"]);

        return services;
    }
}
