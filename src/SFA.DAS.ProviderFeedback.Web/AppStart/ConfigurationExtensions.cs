using System.Diagnostics.CodeAnalysis;
using SFA.DAS.Configuration.AzureTableStorage;

namespace SFA.DAS.ProviderFeedback.Web.AppStart;

[ExcludeFromCodeCoverage]
public static class ConfigurationExtensions
{
    public static IConfigurationRoot LoadConfiguration(this IConfiguration config, IHostEnvironment environment, bool isIntegrationTest)
    {
        // 1. appsettings.json - defaults and the settings needed to connect to Azurite
        var configBuilder = new ConfigurationBuilder()
            .SetBasePath(environment.ContentRootPath)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false);

        // 2. Configuration table in Azure Table Storage / Azurite - shared service settings
        if (!isIntegrationTest)
        {
            configBuilder.AddAzureTableStorage(options =>
            {
                options.ConfigurationKeys = config["ConfigNames"]!.Split(",");
                options.StorageConnectionString = config["ConfigurationStorageConnectionString"];
                options.EnvironmentName = config["EnvironmentName"];
                options.PreFixConfigurationKeys = false;
            }
            );
        }

        // 3. appsettings.{Environment}.json - local overrides
        // 4. Environment variables - explicit overrides
        configBuilder
            .AddJsonFile($"appsettings.{environment.EnvironmentName}.json", optional: true, reloadOnChange: false)
            .AddEnvironmentVariables();

        return configBuilder.Build();
    }
}