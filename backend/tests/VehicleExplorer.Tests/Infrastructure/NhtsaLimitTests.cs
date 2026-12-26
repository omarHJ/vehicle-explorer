using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VehicleExplorer.Application;
using VehicleExplorer.Infrastructure;
using VehicleExplorer.Infrastructure.Nhtsa;

namespace VehicleExplorer.Tests.Infrastructure;

public sealed class NhtsaLimitTests : IDisposable
{
    private readonly CancellationTokenSource _visitor = new();
    private readonly ServiceProvider _services;
    private int _sentCalls;

    public NhtsaLimitTests()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection([new("Nhtsa:BaseUrl", "https://nhtsa.test/")])
            .Build();

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddLogging();
        services.AddInfrastructure();
        services.AddHttpClient<NhtsaVehicleCatalog>()
            .ConfigurePrimaryHttpMessageHandler(() => new StubHttpHandler(Answer));

        _services = services.BuildServiceProvider();
    }

    public void Dispose()
    {
        _services.Dispose();
        _visitor.Dispose();
    }

    [Fact]
    public async Task Never_sends_waiting_calls_of_a_visitor_who_moved_on()
    {
        var calls = StartCalls(35);

        await _visitor.CancelAsync();
        // If the waiting calls kept their place in the queue, this would take 8 seconds.
        await Task.WhenAll(calls).ContinueWith(_ => { }).WaitAsync(TimeSpan.FromSeconds(5));

        // 20 are sent at once, and 2 more for every second a slow machine needs.
        Assert.InRange(_sentCalls, 20, 26);
    }

    [Fact]
    public async Task Reports_a_failure_when_too_many_calls_are_waiting()
    {
        var calls = StartCalls(60);

        await Assert.ThrowsAsync<CatalogUnavailableException>(() => calls[^1]);

        await _visitor.CancelAsync();
        await Task.WhenAll(calls).ContinueWith(_ => { });
    }

    private Task[] StartCalls(int count) =>
        Enumerable.Range(1, count)
            .Select(makeId => (Task)_services
                .GetRequiredService<NhtsaVehicleCatalog>()
                .GetVehicleTypesAsync(makeId, _visitor.Token))
            .ToArray();

    private HttpResponseMessage Answer()
    {
        Interlocked.Increment(ref _sentCalls);
        return new HttpResponseMessage { Content = new StringContent("""{"Results":[]}""") };
    }
}