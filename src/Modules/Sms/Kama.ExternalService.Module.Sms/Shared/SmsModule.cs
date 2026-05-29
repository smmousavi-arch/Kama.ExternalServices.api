using System.Data;
using Kama.ExternalService.Module.Sms.Features.SendSms.ByMagfaProvider.Shared;
using Kama.ExternalService.Module.Sms.Features.SendSms.ByChaparProvider.Shared;
using Kama.ExternalService.Module.Sms.Features.SendSms.ByTalirkouProvider.Shared;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Kama.ExternalService.Module.Sms.Shared;

public static class SmsModule
{
    public static IServiceCollection AddSmsModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<MagfaOptions>(configuration.GetSection(MagfaOptions.SectionName));
        services.AddOptionsWithValidateOnStart<MagfaOptions>(MagfaOptions.SectionName);

        MagfaOptions? magfaConfig = configuration.GetSection(MagfaOptions.SectionName).Get<MagfaOptions>();
        if (magfaConfig is null)
        {
            throw new NoNullAllowedException("magfa config is null");
        }

        if (magfaConfig.UseFakeSender)
        {
            services.AddScoped<IMagfaService, FakeMagfaService>();
            services.AddHealthChecks().AddCheck<FakeMagfaService>("MafgaService", tags: ["ready"]);
        }
        else
        {
            services.AddScoped<IMagfaService, MagfaService>();
            services.AddHealthChecks().AddCheck<MagfaService>("MafgaService", tags: ["ready"]);
        }

        services.Configure<TalirkouOptions>(configuration.GetSection(TalirkouOptions.SectionName));
        services.AddOptionsWithValidateOnStart<TalirkouOptions>(TalirkouOptions.SectionName);

        TalirkouOptions? talirkouConfig = configuration.GetSection(TalirkouOptions.SectionName).Get<TalirkouOptions>();
        if (talirkouConfig is null)
        {
            throw new NoNullAllowedException("talirkou config is null");
        }

        if (talirkouConfig.UseFakeSender)
        {
            services.AddScoped<ITalirkouService, FakeTalirkouService>();
            services.AddHealthChecks().AddCheck<FakeTalirkouService>("TalirkouService", tags: ["ready"]);
        }
        else
        {
            services.AddScoped<ITalirkouService, TalirkouService>();
            services.AddHealthChecks().AddCheck<TalirkouService>("TalirkouService", tags: ["ready"]);
        }

        services.Configure<ChaparOptions>(configuration.GetSection(ChaparOptions.SectionName));
        services.AddOptionsWithValidateOnStart<ChaparOptions>(ChaparOptions.SectionName);

        ChaparOptions? chaparConfig = configuration.GetSection(ChaparOptions.SectionName).Get<ChaparOptions>();
        if (chaparConfig is null)
        {
            throw new NoNullAllowedException("chapar config is null");
        }

        if (chaparConfig.UseFakeSender)
        {
            services.AddScoped<IChaparService, FakeChaparService>();
            services.AddHealthChecks().AddCheck<FakeChaparService>("ChaparService", tags: ["ready"]);
        }
        else
        {
            services.AddScoped<IChaparService, ChaparService>();
            services.AddHealthChecks().AddCheck<ChaparService>("ChaparService", tags: ["ready"]);
        }

        return services;
    }
}

