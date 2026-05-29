using System.Reflection;
namespace Kama.Application;

public static class CustomEnviroment
{
    private const string _buildConfigurationVariableName = "BUILD_CONFIGURATION";

    public static bool IsProduction()
    {
        string? buildConfigurationName = Environment.GetEnvironmentVariable(_buildConfigurationVariableName)
                                  ?? (Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly())
                                     .GetCustomAttribute<AssemblyConfigurationAttribute>()?.Configuration
                                  ?? "Debug";

        return buildConfigurationName == "Release";
    }

    public static string GetBuildConfigurationName()
    {
        string? buildConfigurationName = Environment.GetEnvironmentVariable(_buildConfigurationVariableName)
                                 ?? (Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly())
                                    .GetCustomAttribute<AssemblyConfigurationAttribute>()?.Configuration
                                 ?? "Debug";

        return buildConfigurationName;
    }
}
