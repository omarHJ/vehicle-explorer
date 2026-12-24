using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

using VehicleExplorer.Api.Contracts;
using VehicleExplorer.Api.Lookup;
using VehicleExplorer.Api.Nhtsa;

namespace VehicleExplorer.Api.Tests;

public class VehicleLookupServiceTests
{
    private readonly FakeNhtsaClient _nhtsa = new();
    private readonly VehicleLookupService _lookup;

    public VehicleLookupServiceTests()
    {
        _lookup = new VehicleLookupService(
            _nhtsa,
            new MemoryCache(new MemoryCacheOptions()),
            Options.Create(new LookupOptions()),
            NullLogger<VehicleLookupService>.Instance);
    }

    [Fact]
    public async Task Trims_and_sorts_makes_and_skips_empty_names()
    {
        _nhtsa.Makes.AddRange([new(2, "honda "), new(1, "BMW"), new(3, " "), new(4, "Acura")]);

        var makes = await _lookup.GetMakesAsync(CancellationToken.None);

        Assert.Equal([new MakeDto(4, "Acura"), new MakeDto(1, "BMW"), new MakeDto(2, "honda")], makes);
    }

    [Fact]
    public async Task Asks_nhtsa_only_once_for_the_same_data()
    {
        await _lookup.GetMakesAsync(CancellationToken.None);
        await _lookup.GetMakesAsync(CancellationToken.None);

        Assert.Equal(1, _nhtsa.MakesCalls);
    }

    [Fact]
    public async Task Does_not_cache_a_failure()
    {
        _nhtsa.Failure = new NhtsaException("down", isTimeout: false);
        await Assert.ThrowsAsync<NhtsaException>(() => _lookup.GetMakesAsync(CancellationToken.None));

        _nhtsa.Failure = null;
        _nhtsa.Makes.Add(new(1, "BMW"));

        Assert.Single(await _lookup.GetMakesAsync(CancellationToken.None));
    }

    [Fact]
    public async Task Lists_a_model_once_even_if_nhtsa_repeats_it()
    {
        _nhtsa.Models.AddRange([new(1801, "F-250"), new(1801, "F-250"), new(1781, "F-150")]);

        var models = await _lookup.GetModelsAsync(460, 2015, null, CancellationToken.None);

        Assert.Equal([new ModelDto(1781, "F-150"), new ModelDto(1801, "F-250")], models);
    }

    [Fact]
    public async Task Filters_by_type_name_but_keeps_only_the_exact_type()
    {
        _nhtsa.VehicleTypes.AddRange([new(2, "Passenger Car"), new(7, "Multipurpose Passenger Vehicle (MPV)")]);
        _nhtsa.Models.AddRange([new(1, "Civic", 2), new(2, "CR-V", 7)]);

        var models = await _lookup.GetModelsAsync(474, 2015, 2, CancellationToken.None);

        Assert.Equal(["Passenger Car"], _nhtsa.RequestedTypeNames);
        Assert.Equal([new ModelDto(1, "Civic")], models);
    }

    [Fact]
    public async Task Keeps_filtered_and_unfiltered_lists_apart_in_the_cache()
    {
        _nhtsa.VehicleTypes.Add(new(2, "Passenger Car"));
        _nhtsa.Models.AddRange([new(1, "Civic", 2), new(2, "CR-V", 7)]);

        Assert.Equal(2, (await _lookup.GetModelsAsync(474, 2015, null, CancellationToken.None)).Count);
        Assert.Single(await _lookup.GetModelsAsync(474, 2015, 2, CancellationToken.None));
    }

    [Fact]
    public async Task Returns_nothing_for_a_type_the_make_does_not_have()
    {
        var models = await _lookup.GetModelsAsync(474, 2015, 99, CancellationToken.None);

        Assert.Empty(models);
        Assert.Empty(_nhtsa.RequestedTypeNames); // NHTSA was not asked for models at all
    }

    [Theory]
    [InlineData(1980, false)]
    [InlineData(1981, true)]
    [InlineData(2027, true)]
    [InlineData(2028, false)]
    public void Accepts_years_from_1981_to_next_year(int year, bool expected)
    {
        var range = new ModelYearRange(Options.Create(new LookupOptions()), new FixedClock(2026));

        Assert.Equal(expected, range.Contains(year));
    }
}