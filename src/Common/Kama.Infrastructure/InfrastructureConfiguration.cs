using Kama.Application;
using Kama.Application.Caching;
using Kama.Application.Data;
using Kama.Application.EventBus;
using Kama.Application.RequestInfos;
using Kama.Domain;
using Kama.Infrastructure.Caching;
using Kama.Infrastructure.Data;
using Kama.Infrastructure.Interceptors;
using Kama.Infrastructure.RequestInfos;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using StackExchange.Redis;

namespace Kama.Infrastructure;

public static class InfrastructureConfiguration
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        Action<IBusRegistrationConfigurator>? configure = null)
    {
        services.Configure<SerilogOptions>(configuration.GetSection(SerilogOptions.SectionName));
        services.AddOptionsWithValidateOnStart<SerilogOptions>(SerilogOptions.SectionName);

        services.AddMassTransit(x => x.UsingInMemory());
        services.AddHttpContextAccessor();
        services.AddTransient<IDbConnectionFactory>(sp => new DbConnectionFactory(configuration));
        services.TryAddSingleton<PublishDomainEventsInterceptor>();
        services.TryAddSingleton<IDateTimeProvider, DateTimeProvider>();
        services.TryAddSingleton<INumberGenerator, NumberGenerator>();
        services.TryAddSingleton<ITokenService, JwtTokenService>();
        services.TryAddSingleton<IHashService, Sha256HashService>();
        services.TryAddSingleton<IRequestInfo, RequestInfo>();
        services.TryAddSingleton<IEventBus, EventBus.EventBus>();


        try
        {
            string redisConnectionString = configuration.GetConnectionString("Cache") ?? "";

            IConnectionMultiplexer connectionMultiplexer = ConnectionMultiplexer.Connect(redisConnectionString);

            services.AddSingleton(connectionMultiplexer);

            services.AddStackExchangeRedisCache(options =>
                options.ConnectionMultiplexerFactory = () => Task.FromResult(connectionMultiplexer));
        }
        catch
        {
            services.AddDistributedMemoryCache();
        }

        services.TryAddSingleton<ICacheService, CacheService>();

        return services;
    }
}
