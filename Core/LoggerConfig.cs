using Serilog;
using Serilog.Events;

namespace Novice.Core;

/// <summary>
/// Provides centralized Serilog configuration for the application
/// </summary>
public static class LoggerConfig
{
    /// <summary>
    /// Creates a configured Serilog logger with console and file sinks
    /// </summary>
    /// <param name="minimumLevel">Minimum log level (default: Information)</param>
    /// <param name="logFilePath">Path to log file (default: logs/novice-.log)</param>
    /// <returns>Configured Serilog logger</returns>
    public static ILogger CreateLogger(
        LogEventLevel minimumLevel = LogEventLevel.Information,
        string logFilePath = "logs/novice-.log")
    {
        return new LoggerConfiguration()
            .MinimumLevel.Is(minimumLevel)
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override("System", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .Enrich.WithThreadId()
            .Enrich.WithMachineName()
            .WriteTo.Console(
                outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
            .WriteTo.File(
                path: logFilePath,
                rollingInterval: RollingInterval.Day,
                outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} {Level:u3}] [{SourceContext}] {Message:lj}{NewLine}{Exception}",
                retainedFileCountLimit: 30)
            .CreateLogger();
    }

    /// <summary>
    /// Creates a logger from appsettings.json configuration
    /// </summary>
    /// <param name="environment">Environment name (Development, Test, Production). Defaults to Test.</param>
    /// <returns>Configured Serilog logger from appsettings</returns>
    public static ILogger CreateLoggerFromConfiguration(string environment = "Test")
    {
        var configuration = ConfigurationHelper.BuildConfiguration(environment);

        return new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .CreateLogger();
    }

    /// <summary>
    /// Creates a logger configured for debugging with verbose output
    /// </summary>
    /// <returns>Configured Serilog logger with Debug level</returns>
    public static ILogger CreateDebugLogger()
    {
        return CreateLogger(LogEventLevel.Debug);
    }

    /// <summary>
    /// Creates a logger configured for testing with minimal output
    /// </summary>
    /// <returns>Configured Serilog logger for tests</returns>
    public static ILogger CreateTestLogger()
    {
        return new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.Console(
                outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
            .CreateLogger();
    }
}
