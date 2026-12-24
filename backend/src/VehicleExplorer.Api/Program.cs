using Scalar.AspNetCore;
using VehicleExplorer.Api.Errors;
using VehicleExplorer.Application;
using VehicleExplorer.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<CatalogUnavailableHandler>();

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<VehicleLookupService>();
builder.Services.AddInfrastructure();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages(); // Gives empty errors, such as an unknown route, a ProblemDetails body too.

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();