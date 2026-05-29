using Flurl.Http;
using HealthChecks.UI.Client;
using Kama.Application;
using Kama.ExternalService.Api.Extensions;
using Kama.ExternalService.Api.Middlewares;
using Kama.ExternalService.Module.CentralBank.Shared;
using Kama.ExternalService.Module.BankAccountManagement.Infrastructure;
using Kama.ExternalService.Module.SabtAhval.Shared;
using Kama.ExternalService.Module.Sms.Shared;
using Kama.ExternalService.Module.Shahkar.Shared;
using Kama.ExternalService.Module.PostalCode.Shared;
using Kama.ExternalService.Module.ICT.Shared;
using Kama.ExternalService.Module.BonyadShahid.Shared;
using Kama.ExternalService.Module.VezarateOlum.Shared;
using Kama.ExternalService.Module.SabteAsnadVaAmlak.Shared;
using Kama.Infrastructure;
using Kama.Infrastructure.Configuration;
using Kama.Infrastructure.Logging;
using Kama.Presentation.EndPoints;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Scalar.AspNetCore;
using Serilog;

using sabtAhvalAssembly = Kama.ExternalService.Module.SabtAhval.Shared.AssemblyReference;

using shahkarAssembly = Kama.ExternalService.Module.Shahkar.Shared.AssemblyReference;

using postalCodeAssembly = Kama.ExternalService.Module.PostalCode.Shared.AssemblyReference;

using ictAssembly = Kama.ExternalService.Module.ICT.Shared.AssemblyReference;

using bonyadShahidAssembly = Kama.ExternalService.Module.BonyadShahid.Shared.AssemblyReference;

using vezarateOlumAssembly = Kama.ExternalService.Module.VezarateOlum.Shared.AssemblyReference;

using sabteAsnadVaAmlakAssembly = Kama.ExternalService.Module.SabteAsnadVaAmlak.Shared.AssemblyReference;

using smsAssebly = Kama.ExternalService.Module.Sms.Shared.AssemblyReference;

using centralBankAssembly = Kama.ExternalService.Module.CentralBank.Shared.AssemblyReference;

using bankAccountManagementApplicationAssembly = Kama.ExternalService.Module.BankAccountManagement.Application.AssemblyReference;
using bankAccountManagementPresentationAssembly = Kama.ExternalService.Module.BankAccountManagement.Presentation.AssemblyReference;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddModuleConfiguration(["sabtAhval", "shahkar", "sms", "centralBank", "bankAccountManagement", "postalCode", "ict", "bonyadShahid", "vezarateOlum", "sabteAsnadVaAmlak"]);

// Add Serilog Logger (configured from appsettings.json)
builder.AddSerilogLogger();

string redisConnectionString = builder.Configuration.GetConnectionStringOrThrow("Cache") ?? "";

builder.Services
    .AddHealthChecks()
    .AddRedis(redisConnectionString, timeout: TimeSpan.FromSeconds(5), tags: ["ready"]);

string corsPolicyName = builder.AddCorsPolicy();

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddApplication(
    [sabtAhvalAssembly.Assembly,
    shahkarAssembly.Assembly,
    smsAssebly.Assembly,
    centralBankAssembly.Assembly,
    bankAccountManagementApplicationAssembly.Assembly,
    postalCodeAssembly.Assembly,
    ictAssembly.Assembly,
    bonyadShahidAssembly.Assembly,
    vezarateOlumAssembly.Assembly,
    sabteAsnadVaAmlakAssembly.Assembly]);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddEndpoints(
    sabtAhvalAssembly.Assembly,
    shahkarAssembly.Assembly,
    smsAssebly.Assembly,
    centralBankAssembly.Assembly,
    bankAccountManagementPresentationAssembly.Assembly,
    postalCodeAssembly.Assembly,
    ictAssembly.Assembly,
    bonyadShahidAssembly.Assembly,
    vezarateOlumAssembly.Assembly,
    sabteAsnadVaAmlakAssembly.Assembly);

builder.Services.AddSabtAhvalModule(builder.Configuration);
builder.Services.AddShahkarModule(builder.Configuration);
builder.Services.AddPostalCodeModule(builder.Configuration);
builder.Services.AddSmsModule(builder.Configuration);
builder.Services.AddCentralBankModule(builder.Configuration);
builder.Services.AddBankAccountManagementModule(builder.Configuration);
builder.Services.AddICTModule(builder.Configuration);
builder.Services.AddBonyadShahidModule(builder.Configuration);
builder.Services.AddVezarateOlumModule(builder.Configuration);
builder.Services.AddSabteAsnadVaAmlakModule(builder.Configuration);

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services
    .AddHttpClient()
    .ConfigureHttpClientDefaults(http => http.AddStandardResilienceHandler());

// builder.Services.AddKamaServiceRegistry(builder.Configuration);

WebApplication app = builder.Build();

// ignore ssl-certification validation for all http calls by flurl
FlurlHttp.Clients.WithDefaults(builder =>
    builder.ConfigureInnerHandler(handler =>
    {
        if (handler is HttpClientHandler httpClientHandler)
        {
            httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) =>
            {
                return true;
            };
        }
    }));

app.UseRouting();
app.UseCors(corsPolicyName);
app.UseHttpsRedirection();
app.UseSerilogRequestLogging();

if (!CustomEnviroment.IsProduction())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapEndpoints();
app.UseExceptionHandler();

app.MapHealthChecks("/healthz/live", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse,
    Predicate = _ => false
});

app.MapHealthChecks("/healthz/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready"),
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});


app.Run();
