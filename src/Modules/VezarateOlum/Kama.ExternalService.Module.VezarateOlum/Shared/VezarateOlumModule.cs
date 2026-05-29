using System.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Kama.ExternalService.Module.VezarateOlum.Shared;

public static class VezarateOlumModule
{
    public static IServiceCollection AddVezarateOlumModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<VezarateOlumOptions>(configuration.GetSection(VezarateOlumOptions.SectionName));
        services.AddOptionsWithValidateOnStart<VezarateOlumOptions>(VezarateOlumOptions.SectionName);

        VezarateOlumOptions? config = configuration.GetSection(VezarateOlumOptions.SectionName).Get<VezarateOlumOptions>();
        if (config is null)
        {
            throw new NoNullAllowedException("vezarateOlum config is null");
        }

        return services;
    }
}
