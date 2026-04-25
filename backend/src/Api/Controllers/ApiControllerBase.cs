using Microsoft.AspNetCore.Mvc;

namespace JiuJitsuAcademyMembershipApp.Api.Controllers;

[ApiController]
[Produces("application/json")]
[Route("api/[controller]")]
public abstract class ApiControllerBase : ControllerBase
{
}
