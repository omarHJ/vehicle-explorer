using VehicleExplorer.Api.Lookup;
using VehicleExplorer.Api.Nhtsa;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<NhtsaExceptionHandler>();

builder.Services.AddNhtsaClient();

builder.Services.AddOptions<LookupOptions>()
    .BindConfiguration(LookupOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddMemoryCache(options => options.SizeLimit = 5_000);
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<ModelYearRange>();
builder.Services.AddScoped<VehicleLookupService>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages(); // Gives empty errors, such as an unknown route, a ProblemDetails body too.

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();