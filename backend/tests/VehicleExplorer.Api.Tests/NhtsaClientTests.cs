using System.Net;

using VehicleExplorer.Api.Nhtsa;

namespace VehicleExplorer.Api.Tests;

public class NhtsaClientTests
{
    private static NhtsaClient CreateClient(StubHttpHandler handler) =>
        new(new HttpClient(handler) { BaseAddress = new Uri("https://nhtsa.test/api/vehicles/") });

    [Fact]
    public async Task Reads_nhtsa_field_names()
    {
        var client = CreateClient(StubHttpHandler.Returning(
            """{"Count":1,"Message":"ok","Results":[{"Model_ID":1872,"Model_Name":"Ridgeline","VehicleTypeId":3}]}"""));

        var model = Assert.Single(await client.GetModelsAsync(474, 2015, "Truck", CancellationToken.None));

        Assert.Equal(new NhtsaModel(1872, "Ridgeline", 3), model);
    }

    [Fact]
    public async Task Escapes_the_vehicle_type_in_the_url()
    {
        var handler = StubHttpHandler.Returning("""{"Results":[]}""");

        await CreateClient(handler).GetModelsAsync(
            474, 2015, "Multipurpose Passenger Vehicle (MPV)", CancellationToken.None);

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
        var client = CreateClient(StubHttpHandler.Returning(body, status, type));

        var exception = await Assert.ThrowsAsync<NhtsaException>(() => client.GetMakesAsync(CancellationToken.None));

        Assert.False(exception.IsTimeout);
    }

    [Fact]
    public async Task Reports_a_timeout_as_a_timeout()
    {
        var client = CreateClient(new StubHttpHandler(() => throw new TaskCanceledException("too slow")));

        var exception = await Assert.ThrowsAsync<NhtsaException>(() => client.GetMakesAsync(CancellationToken.None));

        Assert.True(exception.IsTimeout);
    }

    [Fact]
    public async Task Does_not_treat_a_cancelled_request_as_a_failure()
    {
        var client = CreateClient(StubHttpHandler.Returning("""{"Results":[]}"""));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => client.GetMakesAsync(new CancellationToken(canceled: true)));
    }
}