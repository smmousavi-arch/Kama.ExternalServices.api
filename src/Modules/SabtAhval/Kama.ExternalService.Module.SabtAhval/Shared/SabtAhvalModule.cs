using System.Data;
using Kama.ExternalService.Module.SabtAhval.Features.PersonInquiry.Shared;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Kama.ExternalService.Module.SabtAhval.Shared;

public static class SabtAhvalModule
{
    public static IServiceCollection AddSabtAhvalModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<SabtAhvalOptions>(configuration.GetSection(SabtAhvalOptions.SectionName));
        services.AddOptionsWithValidateOnStart<SabtAhvalOptions>(SabtAhvalOptions.SectionName);

        SabtAhvalOptions? sabtAhvalConfig = configuration.GetSection(SabtAhvalOptions.SectionName).Get<SabtAhvalOptions>();
        if (sabtAhvalConfig is null)
        {
            throw new NoNullAllowedException("sabtAhval config is null");
        }

        if (sabtAhvalConfig.UseFakeData)
        {
            services.AddSingleton<ISabteAhvalService, SabtAhvalFakeService>();
            services.AddHealthChecks().AddCheck<SabtAhvalFakeService>("SabtAhvalService", tags: ["ready"]);
        }
        else
        {
            if (sabtAhvalConfig.Provider == SabtAhvalProvider.Gsb)
            {
                services.AddScoped<ISabteAhvalService, SabtAhvalGsbService>();
                services.AddHealthChecks().AddCheck<SabtAhvalGsbService>("SabtAhvalService", tags: ["ready"]);
            }
            else
            {
                services.AddScoped<ISabteAhvalService, SabtAhvalApiManagementService>();
                services.AddHealthChecks().AddCheck<SabtAhvalApiManagementService>("SabtAhvalService", tags: ["ready"]);
            }
        }

        return services;
    }
}
