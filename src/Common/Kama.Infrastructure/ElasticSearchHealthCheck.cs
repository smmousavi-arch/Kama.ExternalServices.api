using Flurl;
using Flurl.Http;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

namespace Kama.Infrastructure;

public sealed class ElasticSearchHealthCheck(IOptionsMonitor<SerilogOptions> optionsMonitor) : IHealthCheck
{

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            SerilogOptions.SerilogSkin skin = optionsMonitor.CurrentValue.WriteTo.Find(x => x.Name == "Elasticsearch");

            ElasticHealthCheckResponse data = await skin!.Args.NodeUris
                .AppendPathSegment("/_cluster/health")
                .AppendQueryParam("pretty", "true")
                .WithTimeout(5)
                .GetJsonAsync<ElasticHealthCheckResponse>(cancellationToken: cancellationToken);

            return data.Status != "Red" ? HealthCheckResult.Healthy() : HealthCheckResult.Unhealthy();
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy(exception: ex);
        }
    }

    private sealed class ElasticHealthCheckResponse
    {
        public string Status { get; set; }
    }
}
