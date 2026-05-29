using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Kama.ExternalService.Sdk.SabtAhval;

public static class DependencyInjection
{
    /// <summary>
    /// Registers <see cref="ISabtAhvalClient"/> using options from <paramref name="configure"/>.
    /// Returns the <see cref="IHttpClientBuilder"/> so callers can chain resilience handlers.
    /// </summary>
    public static IHttpClientBuilder AddSabtAhvalClient(
        this IServiceCollection services,
        Action<SabtAhvalClientOptions> configure)
    {
        services.AddOptions<SabtAhvalClientOptions>()
            .Configure(configure)
            .Validate(o => !string.IsNullOrWhiteSpace(o.BaseUrl), $"{SabtAhvalClientOptions.SectionName}.BaseUrl is required.")
            .ValidateOnStart();

        return services.AddHttpClient<ISabtAhvalClient, SabtAhvalClient>(ConfigureHttpClient);
    }

    /// <summary>
    /// Registers <see cref="ISabtAhvalClient"/> using the named configuration section
    /// <c>SabtAhvalClient</c> (overridable via <see cref="SabtAhvalClientOptions.SectionName"/>).
    /// Returns the <see cref="IHttpClientBuilder"/> so callers can chain resilience handlers.
    /// </summary>
    public static IHttpClientBuilder AddSabtAhvalClient(
        this IServiceCollection services,
        Microsoft.Extensions.Configuration.IConfiguration configuration,
        string sectionName = SabtAhvalClientOptions.SectionName)
    {
        services.AddOptions<SabtAhvalClientOptions>()
            .Bind(configuration.GetSection(sectionName))
            .Validate(o => !string.IsNullOrWhiteSpace(o.BaseUrl), $"{SabtAhvalClientOptions.SectionName}.BaseUrl is required.")
            .ValidateOnStart();

        return services.AddHttpClient<ISabtAhvalClient, SabtAhvalClient>(ConfigureHttpClient);
    }

    private static void ConfigureHttpClient(IServiceProvider sp, HttpClient client)
    {
        SabtAhvalClientOptions options = sp.GetRequiredService<IOptions<SabtAhvalClientOptions>>().Value;

        client.BaseAddress = new Uri(options.BaseUrl);
        client.Timeout = options.Timeout;

        if (!string.IsNullOrWhiteSpace(options.ApiKey))
        {
            client.DefaultRequestHeaders.Add("X-Api-Key", options.ApiKey);
        }
    }
}
