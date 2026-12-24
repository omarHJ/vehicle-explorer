using System.Net;
using System.Net.Http.Json;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

using VehicleExplorer.Api.Nhtsa;

namespace VehicleExplorer.Api.Tests;

/// <summary>Runs the whole API in memory, with only NHTSA replaced.</summary>
public sealed class ApiTests : IDisposable
{
    private readonly FakeNhtsaClient _nhtsa = new();
    private readonly WebApplicationFactory<Program> _app;
    private readonly HttpClient _http;

    public ApiTests()
    {
        _app = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services => services.AddSingleton<INhtsaClient>(_nhtsa)));
        _http = _app.CreateClient();
    }

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task Returns_models_as_id_and_name()
    {
        _nhtsa.Models.Add(new(1863, "Civic"));

        Assert.Equal("""[{"id":1863,"name":"Civic"}]""", await _http.GetStringAsync("/api/makes/474/models?year=2015"));
    }

    [Theory]
    [InlineData("/api/makes/474/models", "year")]
    [InlineData("/api/makes/474/models?year=abc", "year")]
    [InlineData("/api/makes/474/models?year=2100", "year")]
    [InlineData("/api/makes/474/models?year=2015&vehicleTypeId=-1", "vehicleTypeId")]
    [InlineData("/api/makes/0/vehicle-types", "makeId")]
    [InlineData("/api/makes/abc/vehicle-types", "makeId")]
    public async Task Rejects_invalid_input_and_names_the_field(string url, string field)
    {
        var response = await _http.GetAsync(url);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Equal([field], problem!.Errors.Keys);
    }

    [Theory]
    [InlineData(false, HttpStatusCode.BadGateway)]
    [InlineData(true, HttpStatusCode.GatewayTimeout)]
    public async Task Explains_an_nhtsa_failure_without_leaking_details(bool isTimeout, HttpStatusCode expected)
    {
        _nhtsa.Failure = new NhtsaException("internal details", isTimeout);

        var response = await _http.GetAsync("/api/makes");

        Assert.Equal(expected, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
        Assert.DoesNotContain("internal details", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Lists_the_newest_year_first()
    {
        var years = await _http.GetFromJsonAsync<int[]>("/api/model-years");

        Assert.Equal(DateTime.UtcNow.Year + 1, years![0]);
        Assert.Equal(1981, years[^1]);
    }

    [Fact]
    public async Task Stays_healthy_when_nhtsa_is_down()
    {
        _nhtsa.Failure = new NhtsaException("down", isTimeout: false);

        Assert.Equal("Healthy", await _http.GetStringAsync("/health"));
    }
}