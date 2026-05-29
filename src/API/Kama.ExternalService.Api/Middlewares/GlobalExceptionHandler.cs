using System.Reflection;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Kama.ExternalService.Api.Middlewares;

internal class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(exception, "An unexpected error occurred on the server.");

        string details = string.Empty;
        var extensions = new Dictionary<string, object?>
        {
            { "httpVerb", httpContext.Request.Method },
            { "httpRoute", httpContext.Request.RouteValues },
            { "httpQueryString", httpContext.Request.QueryString },
        };


        string? buildConfigurationName = Environment.GetEnvironmentVariable("BUILD_CONFIGURATION")
                                  ?? (Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly())
                                     .GetCustomAttribute<AssemblyConfigurationAttribute>()?.Configuration
                                  ?? "Debug";


        if (buildConfigurationName == "Release")
        {
            details = "An unexpected error occurred on the server. Please try again later or contact support if the issue persists.";
        }
        else
        {
            details += "," + exception.InnerException?.Message;
            details += "," + exception.InnerException?.InnerException?.Message;
            extensions.Add("error", exception.InnerException?.InnerException?.Message);
        }


        var problemDetails = new ProblemDetails
        {
            Title = "Internal Server Error",
            Status = StatusCodes.Status500InternalServerError,
            Detail = details,
            Type = "https://developer.mozilla.org/en-US/docs/Web/HTTP/Status/500",
            Instance = httpContext.Request.Path,
            Extensions = extensions
        };

        httpContext.Response.StatusCode = problemDetails.Status.Value;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
        return true;
    }
}
