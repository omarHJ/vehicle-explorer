using Microsoft.AspNetCore.Mvc;
using VehicleExplorer.Application;

namespace VehicleExplorer.Api.Controllers;

[ApiController]
[Route("api/model-years")]
public sealed class ModelYearsController(TimeProvider clock) : ControllerBase
{
    [HttpGet]
    public IEnumerable<int> GetModelYears() =>
        Enumerable.Range(ModelYear.First, ModelYear.Latest(clock) - ModelYear.First + 1).Reverse();
}