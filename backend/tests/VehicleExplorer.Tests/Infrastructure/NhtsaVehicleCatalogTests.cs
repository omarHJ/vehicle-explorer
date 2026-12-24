using System.Net;
using VehicleExplorer.Application;
using VehicleExplorer.Infrastructure.Nhtsa;

namespace VehicleExplorer.Tests.Infrastructure;

public class NhtsaVehicleCatalogTests
{
    private readonly ModelYear _year = FixedClock.CreateYear(2015);

    private static NhtsaVehicleCatalog CreateCatalog(StubHttpHandler handler) =>
        new(new HttpClient(handler) { BaseAddress = new Uri("https://nhtsa.test/api/vehicles/") });

    [Fact]
    public async Task Trims_and_sorts_makes_and_skips_empty_names()
    {
        var catalog = CreateCatalog(StubHttpHandler.Returning(
            """
            {"Count":4,"Message":"ok","Results":[
              {"Make_ID":2,"Make_Name":"honda "},
              {"Make_ID":1,"Make_Name":"BMW"},
              {"Make_ID":3,"Make_Name":" "},
              {"Make_ID":4,"Make_Name":"Acura"}]}
            """));

        var makes = await catalog.GetMakesAsync(CancellationToken.None);

        Assert.Equal([new Make(4, "Acura"), new Make(1, "BMW"), new Make(2, "honda")], makes);
    }

    [Fact]
    public async Task Keeps_only_the_exact_vehicle_type()
    {
        var catalog = CreateCatalog(StubHttpHandler.Returning(
            """
            {"Results":[
              {"Model_ID":1,"Model_Name":"Civic","VehicleTypeId":2},
              {"Model_ID":2,"Model_Name":"CR-V","VehicleTypeId":7}]}
            """));

        var models = await catalog.GetModelsAsync(
            474,
            _year,
            new VehicleType(2, "Passenger Car"),
            CancellationToken.None
        );

        Assert.Equal([new VehicleModel(1, "Civic")], models);
    }

    [Fact]
    public async Task Escapes_the_vehicle_type_in_the_url()
    {
        var handler = StubHttpHandler.Returning("""{"Results":[]}""");

        await CreateCatalog(handler).GetModelsAsync(
            474,
            _year,
            new VehicleType(7, "Multipurpose Passenger Vehicle (MPV)"),
            CancellationToken.None
        );

        Assert.Equal(
            "https://nhtsa.test/api/vehicles/GetModelsForMakeIdYear/makeId/474/modelyear/2015"
            + "/vehicletype/Multipurpose%20Passenger%20Vehicle%20%28MPV%29?format=json",
            handler.RequestedUri!.AbsoluteUri);
    }

    [Theory]
    [InlineData("oops", HttpStatusCode.InternalServerError, "text/plain")]
    [InlineData("<!DOCTYPE html><html></html>", HttpStatusCode.OK, "text/html")] // NHTSA really does this
    [InlineData("""{"Results":[""", HttpStatusCode.OK, "application/json")]
    [InlineData("""{"Message":"no results field"}""", HttpStatusCode.OK, "application/json")]
    public async Task Turns_every_bad_answer_into_one_exception(string body, HttpStatusCode status, string type)
    {
        var catalog = CreateCatalog(StubHttpHandler.Returning(body, status, type));

        var exception = await Assert.ThrowsAsync<CatalogUnavailableException>(
            () => catalog.GetMakesAsync(CancellationToken.None));

        Assert.False(exception.IsTimeout);
    }

    [Fact]
    public async Task Reports_a_timeout_as_a_timeout()
    {
        var catalog = CreateCatalog(new StubHttpHandler(() => throw new TaskCanceledException("too slow")));

        var exception = await Assert.ThrowsAsync<CatalogUnavailableException>(
            () => catalog.GetMakesAsync(CancellationToken.None));

        Assert.True(exception.IsTimeout);
    }

    [Fact]
    public async Task Does_not_treat_a_cancelled_request_as_a_failure()
    {
        var catalog = CreateCatalog(StubHttpHandler.Returning("""{"Results":[]}"""));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => catalog.GetMakesAsync(new CancellationToken(canceled: true)));
    }
}