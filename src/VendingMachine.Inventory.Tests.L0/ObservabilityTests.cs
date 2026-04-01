using System.Collections.Concurrent;
using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace VendingMachine.Inventory.Tests.L0;

/// <summary>
/// L0 tests verifying that service operations emit Activity spans and record
/// the expected tags, enabling AI agents to consume observability data in self-service.
/// </summary>
[Trait("Level", "L0")]
public sealed class ObservabilityTests
{
    private const string InventoryActivitySourceName = "VendingMachine.Inventory";

    [Fact]
    public async Task CreateProduct_EmitsActivitySpanWithOkStatus()
    {
        // Arrange
        var activities = new ConcurrentBag<Activity>();
        using var listener = BuildListener(activities);

        var (service, _) = BuildInventoryService();

        // Act
        await service.CreateProduct(new Product("COLA", "Coca Cola", 1.50m));

        // Assert
        var span = Assert.Single(activities.ToList(), a => a.DisplayName == "InventoryService.CreateProduct");
        Assert.Equal(ActivityStatusCode.Ok, span.Status);
        Assert.True(span.Duration.TotalMilliseconds >= 0);
    }

    [Fact]
    public async Task CreateProduct_WithInvalidPrice_EmitsActivitySpanWithErrorStatus()
    {
        // Arrange
        var activities = new ConcurrentBag<Activity>();
        using var listener = BuildListener(activities);

        var (service, _) = BuildInventoryService();

        // Act
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => service.CreateProduct(new Product("COLA", "Coca Cola", -1.00m)));

        // Assert
        var span = Assert.Single(activities.ToList(), a => a.DisplayName == "InventoryService.CreateProduct");
        Assert.Equal(ActivityStatusCode.Error, span.Status);
    }

    [Fact]
    public async Task ListProducts_EmitsActivitySpan()
    {
        // Arrange
        var activities = new ConcurrentBag<Activity>();
        using var listener = BuildListener(activities);

        var (service, _) = BuildInventoryService();

        // Act
        await service.ListProducts();

        // Assert
        Assert.Contains(activities.ToList(), a => a.DisplayName == "InventoryService.ListProducts");
    }

    [Fact]
    public async Task GetProductByCode_EmitsActivitySpanWithParameterTag()
    {
        // Arrange
        var activities = new ConcurrentBag<Activity>();
        using var listener = BuildListener(activities);

        var (service, _) = BuildInventoryService();
        await service.CreateProduct(new Product("WATER", "Water", 1.00m));
        while (!activities.IsEmpty) activities.TryTake(out _);

        // Act
        await service.GetProductByCode("WATER");

        // Assert
        var snapshot = activities.ToList();
        var span = Assert.Single(snapshot, a => a.DisplayName == "InventoryService.GetProductByCode");
        Assert.Equal(ActivityStatusCode.Ok, span.Status);
        var parametersTag = span.Tags.FirstOrDefault(t => t.Key == "operation.parameters");
        Assert.NotNull(parametersTag.Value);
        Assert.Contains("WATER", parametersTag.Value);
    }

    private static ActivityListener BuildListener(ConcurrentBag<Activity> activities)
    {
        var listener = new ActivityListener
        {
            ShouldListenTo = source => source.Name == InventoryActivitySourceName,
            Sample = (ref ActivityCreationOptions<ActivityContext> _) =>
                ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = activity => activities.Add(activity)
        };
        ActivitySource.AddActivityListener(listener);
        return listener;
    }

    private static (IInventoryService Service, IInventoryRepository Repository) BuildInventoryService()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddInventoryModuleForTests();

        var serviceProvider = services.BuildServiceProvider();
        return (
            serviceProvider.GetRequiredService<IInventoryService>(),
            serviceProvider.GetRequiredService<IInventoryRepository>()
        );
    }
}
