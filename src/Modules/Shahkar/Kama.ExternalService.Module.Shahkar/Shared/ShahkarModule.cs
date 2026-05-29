using System.Data;
using Kama.ExternalService.Module.Shahkar.Features.ValidateCellPhone.Shared;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Kama.ExternalService.Module.Shahkar.Shared;

public static class ShahkarModule
{
    public static IServiceCollection AddShahkarModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ShahkarOptions>(configuration.GetSection(ShahkarOptions.SectionName));
        services.AddOptionsWithValidateOnStart<ShahkarOptions>(ShahkarOptions.SectionName);

        ShahkarOptions? shahkarConfig = configuration.GetSection(ShahkarOptions.SectionName).Get<ShahkarOptions>();
        if (shahkarConfig is null)
        {
            throw new NoNullAllowedException("shahkar config is null");
        }

        if (shahkarConfig.UseFakeData)
        {
            services.AddSingleton<IShahkarService, FakeShahkarService>();
            services.AddHealthChecks().AddCheck<FakeShahkarService>("ShahkarService", tags: ["ready"]);
        }
        else
        {
            if (shahkarConfig.Provider == ShahkarProvider.Gsb)
            {
                services.AddScoped<IShahkarService, ShahkarGsbService>();
                services.AddHealthChecks().AddCheck<ShahkarGsbService>("ShahkarService", tags: ["ready"]);
            }
            else
            {
                services.AddScoped<IShahkarService, ShahkarApiManagementService>();
                services.AddHealthChecks().AddCheck<ShahkarApiManagementService>("ShahkarService", tags: ["ready"]);
            }
        }

        return services;
    }
}
