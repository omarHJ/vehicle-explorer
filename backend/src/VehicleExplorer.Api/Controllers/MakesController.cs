using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using VehicleExplorer.Api.Contracts;
using VehicleExplorer.Application;

namespace VehicleExplorer.Api.Controllers;

[ApiController]
[Route("api/makes")]
public sealed class MakesController(VehicleLookupService lookup, TimeProvider clock) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<MakeDto>> GetMakes(CancellationToken cancellationToken)
    {
        var makes = await lookup.GetMakesAsync(cancellationToken);

        return makes.Select(make => new MakeDto(make.Id, make.Name));
    }

    [HttpGet("{makeId}/models")]
    public async Task<ActionResult<IEnumerable<ModelDto>>> GetModels(
        [Range(1, int.MaxValue)] int makeId,
        [FromQuery, BindRequired] int year,
        CancellationToken cancellationToken)
    {
        if (!ModelYear.TryCreate(year, clock, out var modelYear))
        {
            ModelState.AddModelError(
                nameof(year),
                $"The year must be between {ModelYear.First} and {ModelYear.Latest(clock)}."
            );

            return ValidationProblem(ModelState);
        }

        var models = await lookup.GetLineupAsync(
            makeId,
            modelYear,
            cancellationToken
        );

        return Ok(models.Select(ToDto));
    }

    private static ModelDto ToDto(LineupModel model) =>
        new(
            model.Id,
            model.Name,
            model.VehicleTypes.Select(type => new VehicleTypeDto(type.Id, type.Name))
        );
}