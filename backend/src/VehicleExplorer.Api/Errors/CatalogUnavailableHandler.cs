using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using VehicleExplorer.Application;

namespace VehicleExplorer.Api.Errors;

/// <summary>Turns a data source failure into 502 or 504. Any other exception becomes the default 500.</summary>
public sealed class CatalogUnavailableHandler(
    IProblemDetailsService problemDetails,
    ILogger<CatalogUnavailableHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not CatalogUnavailableException unavailable)
        {
            return false;
        }

        logger.LogError(exception, "Vehicle data unavailable for {Path}", httpContext.Request.Path);

        httpContext.Response.StatusCode = unavailable.IsTimeout
            ? StatusCodes.Status504GatewayTimeout
            : StatusCodes.Status502BadGateway;

        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new ProblemDetails
            {
                Status = httpContext.Response.StatusCode,
                Title = "Vehicle data provider unavailable",
                Detail = "The NHTSA vehicle service is not responding right now. Please try again in a moment.",
            },
        });
    }
}