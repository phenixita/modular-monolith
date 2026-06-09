using System.CommandLine;
using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using VendingMachine.Reporting.Abstractions;

internal static class ReportingCommands
{
    public static Command Build(CliOptions options)
    {
        var reportingCommand = new Command("reporting", "View reporting and dashboard statistics.");
        var dashboardCommand = BuildDashboardCommand(options);
        reportingCommand.AddCommand(dashboardCommand);

        return reportingCommand;
    }

    private static Command BuildDashboardCommand(CliOptions options)
    {
        var dashboardCommand = new Command("dashboard", "Display dashboard statistics with revenue totals and order metrics.");

        dashboardCommand.SetHandler(async context =>
        {
            var format = CliCommandExecution.GetFormat(context, options);
            var configFile = CliCommandExecution.GetConfigFile(context, options);

            context.ExitCode = await CliCommandExecution.ExecuteAsync(async () =>
            {
                var config = CliConfigurationLoader.Load(configFile);
                using var provider = CliServiceProviderFactory.Build(config);
                using var scope = provider.CreateScope();
                var reportingService = scope.ServiceProvider.GetRequiredService<IReportingService>();

                var stats = await reportingService.GetDashboardStatsAsync(CancellationToken.None);

                CliOutputWriter.Write(format,
                    new
                    {
                        totalRevenue = stats.TotalRevenue,
                        orderCount = stats.OrderCount,
                        averageOrderValue = stats.AverageOrderValue
                    },
                    $"Dashboard Statistics{Environment.NewLine}" +
                    $"==================={Environment.NewLine}" +
                    $"Total Revenue: {CliParsing.FormatMoney(stats.TotalRevenue)}{Environment.NewLine}" +
                    $"Total Orders: {stats.OrderCount.ToString(CultureInfo.InvariantCulture)}{Environment.NewLine}" +
                    $"Average Order Value: {CliParsing.FormatMoney(stats.AverageOrderValue)}");
            }, context);
        });

        return dashboardCommand;
    }
}
