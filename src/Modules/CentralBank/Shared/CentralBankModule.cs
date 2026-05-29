using System.Data;
using Kama.ExternalService.Module.CentralBank.ShebaInquiry.Shared;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Kama.ExternalService.Module.CentralBank.Shared;

public static class CentralBankModule
{
    public static IServiceCollection AddCentralBankModule(this IServiceCollection services, IConfiguration configuration)
    {
        // Central Bank configuration
        services.Configure<CentralBankOptions>(configuration.GetSection(CentralBankOptions.SectionName));
        services.AddOptionsWithValidateOnStart<CentralBankOptions>(CentralBankOptions.SectionName);

        CentralBankOptions? centralBankConfig = configuration.GetSection(CentralBankOptions.SectionName).Get<CentralBankOptions>();
        if (centralBankConfig is not null)
        {
            services.AddHttpClient("CentralBank", client =>
            {
                client.BaseAddress = new Uri(centralBankConfig.BaseUrl);
            });

            if (centralBankConfig.UseFakeService)
            {
                services.AddScoped<ICentralBankService, FakeCentralBankService>();
                //services.AddHealthChecks().AddCheck<FakeCentralBankService>("CentralBankService", tags: ["ready"]);
            }
            else
            {
                services.AddScoped<ICentralBankService, CentralBankService>();
                //services.AddHealthChecks().AddCheck<CentralBankService>("CentralBankService", tags: ["ready"]);
            }
        }

        return services;
    }
}

