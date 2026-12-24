using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using VehicleExplorer.Api.Contracts;
using VehicleExplorer.Api.Lookup;

namespace VehicleExplorer.Api.Controllers;

[ApiController]
[Route("api/makes")]
public sealed class MakesController(VehicleLookupService lookup, ModelYearRange modelYears) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<MakeDto>> GetMakes(CancellationToken cancellationToken) =>
        lookup.GetMakesAsync(cancellationToken);

    [HttpGet("{makeId}/vehicle-types")]
    public Task<IReadOnlyList<VehicleTypeDto>> GetVehicleTypes(
        [Range(1, int.MaxValue)] int makeId, CancellationToken cancellationToken) =>
        lookup.GetVehicleTypesAsync(makeId, cancellationToken);

    [HttpGet("{makeId}/models")]
    public async Task<ActionResult<IReadOnlyList<ModelDto>>> GetModels(
        [Range(1, int.MaxValue)] int makeId,
        [FromQuery, BindRequired] int year,
        [FromQuery, Range(1, int.MaxValue)] int? vehicleTypeId,
        CancellationToken cancellationToken)
    {
        // The last valid year changes over time, so an attribute cannot check it.
        if (!modelYears.Contains(year))
        {
            ModelState.AddModelError(nameof(year), $"The year must be between {modelYears.Min} and {modelYears.Max}.");
            return ValidationProblem(ModelState);
        }

        return Ok(await lookup.GetModelsAsync(makeId, year, vehicleTypeId, cancellationToken));
    }
}