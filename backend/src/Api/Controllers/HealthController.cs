using JiuJitsuAcademyMembershipApp.Application.Common;
using JiuJitsuAcademyMembershipApp.Api.Responses;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Mvc;

namespace JiuJitsuAcademyMembershipApp.Api.Controllers;

[Route("api/health")]
public class HealthController(
    IHostEnvironment hostEnvironment,
    HealthCheckService healthCheckService,
    IAppClock appClock) : ApiControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<HealthResponse>), StatusCodes.Status503ServiceUnavailable)]
    [ProducesResponseType(typeof(ApiResponse<HealthResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<HealthResponse>>> Get(CancellationToken cancellationToken)
    {
        var healthReport = await healthCheckService.CheckHealthAsync(cancellationToken: cancellationToken);
        var statusCode = healthReport.Status == HealthStatus.Healthy
            ? StatusCodes.Status200OK
            : StatusCodes.Status503ServiceUnavailable;

        return StatusCode(statusCode, new ApiResponse<HealthResponse>
        {
            Data = new HealthResponse
            {
                Status = healthReport.Status == HealthStatus.Healthy
                    ? "ok"
                    : healthReport.Status.ToString().ToLowerInvariant(),
                Environment = hostEnvironment.EnvironmentName,
                TimestampUtc = appClock.UtcNow
            }
        });
    }
}
