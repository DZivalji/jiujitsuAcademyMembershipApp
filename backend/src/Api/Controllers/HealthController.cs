using JiuJitsuAcademyMembershipApp.Api.Responses;
using Microsoft.AspNetCore.Mvc;

namespace JiuJitsuAcademyMembershipApp.Api.Controllers;

public class HealthController(IHostEnvironment hostEnvironment) : ApiControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<HealthResponse>), StatusCodes.Status200OK)]
    public ActionResult<ApiResponse<HealthResponse>> Get()
    {
        return Ok(new ApiResponse<HealthResponse>
        {
            Data = new HealthResponse
            {
                Status = "ok",
                Environment = hostEnvironment.EnvironmentName,
                TimestampUtc = DateTime.UtcNow
            }
        });
    }
}
