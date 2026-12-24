using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace VehicleExplorer.Api.Nhtsa;

/// <summary>Turns an NHTSA failure into 502 or 504. Any other exception becomes the default 500.</summary>
public sealed class NhtsaExceptionHandler(
    IProblemDetailsService problemDetails,
    ILogger<NhtsaExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not NhtsaException nhtsaException)
        {
            return false;
        }

        logger.LogError(exception, "NHTSA call failed for {Path}", httpContext.Request.Path);

        httpContext.Response.StatusCode = nhtsaException.IsTimeout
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