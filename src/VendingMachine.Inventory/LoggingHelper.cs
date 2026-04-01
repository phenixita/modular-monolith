using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace VendingMachine.Inventory._Infrastructure;

/// <summary>
/// Internal helper to encapsulate logging and telemetry pattern across service operations.
/// Implements DRY principle to avoid code duplication in service layer.
/// Emits structured logs, distributed traces (ActivitySource) and performance metrics (Meter)
/// so that AI agents can consume telemetry in self-service to iterate on performance targets.
/// </summary>
internal static class LoggingHelper
{
    internal const string ActivitySourceName = "VendingMachine.Inventory";

    // ActivitySource and Meter are intentionally static application-lifetime singletons.
    // This matches the .NET instrumentation pattern (see Microsoft Metrics docs).
    // Disposing them early would deregister the source/meter and break telemetry.
    // The CLR handles cleanup when the process exits.
    private static readonly ActivitySource ActivitySource = new(ActivitySourceName);
    private static readonly Meter Meter = new(ActivitySourceName);
    private static readonly Histogram<long> OperationDuration =
        Meter.CreateHistogram<long>("operation.duration", "ms", "Duration of service operations in milliseconds");

    /// <summary>
    /// Executes an async operation with comprehensive logging (entry, timing, result, errors),
    /// a distributed trace span and a duration histogram measurement.
    /// </summary>
    /// <typeparam name="T">The return type of the operation</typeparam>
    /// <param name="logger">The logger instance</param>
    /// <param name="operationName">The name of the operation (e.g., "InventoryService.GetProduct")</param>
    /// <param name="operation">The async operation to execute</param>
    /// <param name="successLevel">Log level for successful operations (default: Debug)</param>
    /// <param name="parameters">Optional parameters to log at Trace level</param>
    /// <returns>The result of the operation</returns>
    public static async Task<T> ExecuteWithLoggingAsync<T>(
        ILogger logger,
        string operationName,
        Func<Task<T>> operation,
        LogLevel successLevel = LogLevel.Debug,
        object? parameters = null)
    {
        using var activity = ActivitySource.StartActivity(operationName, ActivityKind.Internal);
        var sw = Stopwatch.StartNew();

        if (parameters != null)
        {
            logger.LogTrace("{Operation} parameters {@Parameters}", operationName, parameters);
            activity?.SetTag("operation.parameters", JsonSerializer.Serialize(parameters));
        }

        logger.Log(successLevel, "{Operation} starting", operationName);

        try
        {
            var result = await operation();
            var elapsed = sw.ElapsedMilliseconds;

            logger.Log(successLevel, "{Operation} completed in {ElapsedMs}ms with result {@Result}",
                operationName, elapsed, result);

            activity?.SetStatus(ActivityStatusCode.Ok);
            OperationDuration.Record(elapsed,
                new TagList { { "operation", operationName }, { "status", "ok" } });

            return result;
        }
        catch (Exception ex)
        {
            var elapsed = sw.ElapsedMilliseconds;

            logger.LogError(ex, "{Operation} failed after {ElapsedMs}ms",
                operationName, elapsed);

            activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
            activity?.AddException(ex);
            OperationDuration.Record(elapsed,
                new TagList { { "operation", operationName }, { "status", "error" } });

            throw;
        }
    }

    /// <summary>
    /// Executes an async void operation with comprehensive logging,
    /// a distributed trace span and a duration histogram measurement.
    /// </summary>
    /// <param name="logger">The logger instance</param>
    /// <param name="operationName">The name of the operation</param>
    /// <param name="operation">The async operation to execute</param>
    /// <param name="successLevel">Log level for successful operations (default: Debug)</param>
    /// <param name="parameters">Optional parameters to log at Trace level</param>
    public static async Task ExecuteWithLoggingAsync(
        ILogger logger,
        string operationName,
        Func<Task> operation,
        LogLevel successLevel = LogLevel.Debug,
        object? parameters = null)
    {
        using var activity = ActivitySource.StartActivity(operationName, ActivityKind.Internal);
        var sw = Stopwatch.StartNew();

        if (parameters != null)
        {
            logger.LogTrace("{Operation} parameters {@Parameters}", operationName, parameters);
            activity?.SetTag("operation.parameters", JsonSerializer.Serialize(parameters));
        }

        logger.Log(successLevel, "{Operation} starting", operationName);

        try
        {
            await operation();
            var elapsed = sw.ElapsedMilliseconds;

            logger.Log(successLevel, "{Operation} completed in {ElapsedMs}ms",
                operationName, elapsed);

            activity?.SetStatus(ActivityStatusCode.Ok);
            OperationDuration.Record(elapsed,
                new TagList { { "operation", operationName }, { "status", "ok" } });
        }
        catch (Exception ex)
        {
            var elapsed = sw.ElapsedMilliseconds;

            logger.LogError(ex, "{Operation} failed after {ElapsedMs}ms",
                operationName, elapsed);

            activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
            activity?.AddException(ex);
            OperationDuration.Record(elapsed,
                new TagList { { "operation", operationName }, { "status", "error" } });

            throw;
        }
    }
}
