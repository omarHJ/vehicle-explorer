using Microsoft.AspNetCore.Mvc;
using VehicleExplorer.Api.Lookup;

namespace VehicleExplorer.Api.Controllers;

[ApiController]
[Route("api/model-years")]
public sealed class ModelYearsController(ModelYearRange modelYears) : ControllerBase
{
    [HttpGet]
    public IEnumerable<int> GetModelYears() =>
        Enumerable.Range(modelYears.Min, modelYears.Max - modelYears.Min + 1).Reverse();
}