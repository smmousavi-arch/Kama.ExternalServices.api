using System.Data;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Features.GetInquiryByNationalCode.Shared;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Kama.ExternalService.Module.SabteAsnadVaAmlak.Shared;

public static class SabteAsnadVaAmlakModule
{
    public static IServiceCollection AddSabteAsnadVaAmlakModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<SabteAsnadVaAmlakOptions>(configuration.GetSection(SabteAsnadVaAmlakOptions.SectionName));
        services.AddOptionsWithValidateOnStart<SabteAsnadVaAmlakOptions>(SabteAsnadVaAmlakOptions.SectionName);

        SabteAsnadVaAmlakOptions? config = configuration.GetSection(SabteAsnadVaAmlakOptions.SectionName).Get<SabteAsnadVaAmlakOptions>();
        if (config is null)
        {
            throw new NoNullAllowedException("sabteAsnadVaAmlak config is null");
        }

        if (config.UseFakeData)
        {
            services.AddSingleton<ISabteAsnadVaAmlakService, SabteAsnadVaAmlakFakeService>();
            services.AddHealthChecks().AddCheck<SabteAsnadVaAmlakFakeService>("SabteAsnadVaAmlakService", tags: ["ready"]);
        }
        else if (config.Provider == SabteAsnadVaAmlakProvider.Gsb)
        {
            services.AddScoped<ISabteAsnadVaAmlakService, SabteAsnadVaAmlakGsbService>();
            services.AddHealthChecks().AddCheck<SabteAsnadVaAmlakGsbService>("SabteAsnadVaAmlakService", tags: ["ready"]);
        }
        else
        {
            services.AddScoped<ISabteAsnadVaAmlakService, SabteAsnadVaAmlakApiManagementService>();
            services.AddHealthChecks().AddCheck<SabteAsnadVaAmlakApiManagementService>("SabteAsnadVaAmlakService", tags: ["ready"]);
        }

        return services;
    }
}
