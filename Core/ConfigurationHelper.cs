using Microsoft.Extensions.Configuration;

namespace Novice.Core;

/// <summary>
/// Provides centralized configuration management for the application
/// </summary>
public static class ConfigurationHelper
{
    /// <summary>
    /// Builds and returns the application configuration from appsettings files
    /// </summary>
    /// <param name="environment">Environment name (Development, Test, Production). Defaults to Test.</param>
    /// <returns>Configured IConfiguration instance</returns>
    public static IConfiguration BuildConfiguration(string environment = "Test")
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true)
            .AddEnvironmentVariables();

        return builder.Build();
    }

    /// <summary>
    /// Gets a configuration value by key
    /// </summary>
    /// <typeparam name="T">Type to convert the value to</typeparam>
    /// <param name="key">Configuration key (supports nested keys with colon separator, e.g., "Selenium:Browser")</param>
    /// <param name="defaultValue">Default value if key is not found</param>
    /// <param name="environment">Environment name</param>
    /// <returns>Configuration value or default</returns>
    public static T GetValue<T>(string key, T defaultValue, string environment = "Test")
    {
        var config = BuildConfiguration(environment);
        return config.GetValue(key, defaultValue);
    }

    /// <summary>
    /// Gets a configuration section
    /// </summary>
    /// <param name="sectionName">Section name</param>
    /// <param name="environment">Environment name</param>
    /// <returns>Configuration section</returns>
    public static IConfigurationSection GetSection(string sectionName, string environment = "Test")
    {
        var config = BuildConfiguration(environment);
        return config.GetSection(sectionName);
    }
}
