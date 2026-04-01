using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using VendingMachine.Api.Configuration;
using VendingMachine.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddJsonConsole();
builder.Logging.SetMinimumLevel(LogLevel.Trace);

builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService("VendingMachine.Api"))
    .WithTracing(tracing => tracing
        .AddSource("VendingMachine.Inventory")
        .AddSource("VendingMachine.Orders")
        .AddSource("VendingMachine.Cash")
        .AddSource("VendingMachine.Reporting")
        .AddAspNetCoreInstrumentation()
        .AddConsoleExporter())
    .WithMetrics(metrics => metrics
        .AddMeter("VendingMachine.Inventory")
        .AddMeter("VendingMachine.Orders")
        .AddMeter("VendingMachine.Cash")
        .AddMeter("VendingMachine.Reporting")
        .AddAspNetCoreInstrumentation()
        .AddConsoleExporter());

builder.Services.AddModules(builder.Configuration);

var app = builder.Build();

app.UseApiExceptionHandler();
app.MapApiEndpoints();

app.Run();
