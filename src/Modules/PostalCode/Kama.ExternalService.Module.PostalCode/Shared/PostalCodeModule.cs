using System.Data;
using Kama.ExternalService.Module.PostalCode.Features.PostalCodeInquiry.Shared;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Kama.ExternalService.Module.PostalCode.Shared;

public static class PostalCodeModule
{
    public static IServiceCollection AddPostalCodeModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<PostalCodeOptions>(configuration.GetSection(PostalCodeOptions.SectionName));
        services.AddOptionsWithValidateOnStart<PostalCodeOptions>(PostalCodeOptions.SectionName);

        PostalCodeOptions? config = configuration.GetSection(PostalCodeOptions.SectionName).Get<PostalCodeOptions>();
        if (config is null)
        {
            throw new NoNullAllowedException("postalCode config is null");
        }

        if (config.UseFakeData)
        {
            services.AddSingleton<IPostalCodeService, PostalCodeFakeService>();
            services.AddHealthChecks().AddCheck<PostalCodeFakeService>("PostalCodeService", tags: ["ready"]);
        }
        else
        {
            if (config.Provider == PostalCodeProvider.Gsb)
            {
                services.AddScoped<IPostalCodeService, PostalCodeGsbService>();
                services.AddHealthChecks().AddCheck<PostalCodeGsbService>("PostalCodeService", tags: ["ready"]);
            }
            else
            {
                services.AddScoped<IPostalCodeService, PostalCodeApiManagementService>();
                services.AddHealthChecks().AddCheck<PostalCodeApiManagementService>("PostalCodeService", tags: ["ready"]);
            }
        }

        return services;
    }
}
