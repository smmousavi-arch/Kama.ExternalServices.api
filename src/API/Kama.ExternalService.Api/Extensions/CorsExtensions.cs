namespace Kama.ExternalService.Api.Extensions;

internal static class CorsExtensions
{
    internal static string AddCorsPolicy(this WebApplicationBuilder builder)
    {
        string corsPolicyName = builder.Configuration.GetSection("Cors:PolicyName").Get<string>();
        string[]? allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
        string policy = string.IsNullOrWhiteSpace(corsPolicyName) ? "publicCors" : corsPolicyName;

        builder.Services.AddCors(cors => cors.AddPolicy(policy, builder =>
        {
            if (allowedOrigins == null || allowedOrigins.Length == 0)
            {
                builder
                    .AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader();
            }
            else
            {
                builder
                    .WithOrigins(allowedOrigins)
                    .AllowAnyMethod()
                    .AllowAnyHeader();
            }
        }));

        return policy;
    }
}
