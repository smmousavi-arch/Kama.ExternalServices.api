using System.Reflection;
using Kama.Application;
using Winton.Extensions.Configuration.Consul;

namespace Kama.ExternalService.Api.Extensions;

internal static class ModuleConfiguration
{
    internal static void AddModuleConfiguration(this IConfigurationBuilder configurationBuilder, string[] modules)
    {
        string? buildConfigurationName = CustomEnviroment.GetBuildConfigurationName();

        bool ignoreBuildConfigName = buildConfigurationName == "Debug" || buildConfigurationName == "Release";

        Console.WriteLine("Environment: " + buildConfigurationName);

        configurationBuilder.Sources.Clear();

        configurationBuilder.AddJsonFile(path: "appsettings.json", optional: false, reloadOnChange: true);
        if (!ignoreBuildConfigName)
        {
            configurationBuilder.AddJsonFile(path: $"appsettings.{buildConfigurationName}.json", optional: false, reloadOnChange: true);
        }

        //string? projectName = Assembly.GetEntryAssembly()?.GetName().Name;
        //string? consulAddress = configurationBuilder.Build()["ServiceRegistry:ServiceRegistryAddress"];

        foreach (string moduleName in modules)
        {
            AddJsonConfigModuleFile(
                configurationBuilder: configurationBuilder,
                buildConfigurationName: buildConfigurationName,
                ignoreBuildConfigName: ignoreBuildConfigName,
                moduleName: moduleName);

            //AddConsulKeyValueModule(
            //    configurationBuilder: configurationBuilder,
            //    buildConfigurationName: buildConfigurationName,
            //    projectName: projectName,
            //    consulAddress: consulAddress,
            //    moduleName: moduleName);
        }
    }

    //private static void AddConsulKeyValueModule(
    //    IConfigurationBuilder configurationBuilder,
    //    string buildConfigurationName,
    //    string? projectName,
    //    string? consulAddress,
    //    string moduleName)
    //{
    //    if (!string.IsNullOrWhiteSpace(consulAddress))
    //    {
    //        //string configConsulKey = $"{projectName}/{buildConfigurationName}/{moduleName}/modules.{moduleName}.{buildConfigurationName}.json";
    //        //configurationBuilder.AddConsul(configConsulKey, options =>
    //        //{
    //        //    options.ConsulConfigurationOptions = c => c.Address = new Uri(consulAddress!);
    //        //    options.Optional = true;
    //        //    options.ReloadOnChange = true;
    //        //    options.PollWaitTime = TimeSpan.FromSeconds(10);
    //        //});
    //    }
    //}

    private static void AddJsonConfigModuleFile(
        IConfigurationBuilder configurationBuilder,
        string buildConfigurationName,
        bool ignoreBuildConfigName,
        string moduleName)
    {
        string moduleSettingFileName = ignoreBuildConfigName ? $"modules.{moduleName}.json" : $"modules.{moduleName}.{buildConfigurationName}.json";
        configurationBuilder.AddJsonFile(path: moduleSettingFileName, optional: false, reloadOnChange: true);
    }
}
