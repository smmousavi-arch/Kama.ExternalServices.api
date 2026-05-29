using System.Data;
using Kama.ExternalService.Module.BonyadShahid.Features.Inquiry.Shared;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Kama.ExternalService.Module.BonyadShahid.Shared;

public static class BonyadShahidModule
{
    public static IServiceCollection AddBonyadShahidModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<BonyadShahidOptions>(configuration.GetSection(BonyadShahidOptions.SectionName));
        services.AddOptionsWithValidateOnStart<BonyadShahidOptions>(BonyadShahidOptions.SectionName);

        BonyadShahidOptions? config = configuration.GetSection(BonyadShahidOptions.SectionName).Get<BonyadShahidOptions>();
        if (config is null)
        {
            throw new NoNullAllowedException("bonyadShahid config is null");
        }

        if (config.UseFakeData)
        {
            services.AddSingleton<IBonyadShahidService, BonyadShahidFakeService>();
            services.AddHealthChecks().AddCheck<BonyadShahidFakeService>("BonyadShahidService", tags: ["ready"]);
        }
        else
        {
            if (config.Provider == BonyadShahidProvider.Gsb)
            {
                services.AddScoped<IBonyadShahidService, BonyadShahidGsbService>();
                services.AddHealthChecks().AddCheck<BonyadShahidGsbService>("BonyadShahidService", tags: ["ready"]);
            }
            else
            {
                services.AddScoped<IBonyadShahidService, BonyadShahidApiManagementService>();
                services.AddHealthChecks().AddCheck<BonyadShahidApiManagementService>("BonyadShahidService", tags: ["ready"]);
            }
        }

        return services;
    }
}
