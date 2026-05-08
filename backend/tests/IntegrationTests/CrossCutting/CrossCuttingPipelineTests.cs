using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using FluentValidation;
using JiuJitsuAcademyMembershipApp.Api.Controllers;
using JiuJitsuAcademyMembershipApp.Api.Errors;
using JiuJitsuAcademyMembershipApp.Api.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace JiuJitsuAcademyMembershipApp.IntegrationTests.CrossCutting;

public class CrossCuttingPipelineTests : IClassFixture<CrossCuttingPipelineTests.TestApiFactory>
{
    private readonly HttpClient _client;

    public CrossCuttingPipelineTests(TestApiFactory factory)
    {
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    [Fact]
    public async Task ValidationFailures_Should_Return_The_Agreed_Error_Shape()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/test-cross-cutting/validation",
            new TestValidationRequest
            {
                Name = string.Empty
            });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var payload = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();

        payload.Should().NotBeNull();
        payload!.Error.Code.Should().Be(ApiErrorCodes.ValidationError);
        payload.Error.Message.Should().Be("One or more fields are invalid.");
        payload.Error.Details.Should().ContainSingle(detail =>
            detail.Field == nameof(TestValidationRequest.Name) &&
            detail.Message == "Name is required.");
    }

    [Fact]
    public async Task UnhandledExceptions_Should_Return_Standard_Internal_Error_Response()
    {
        var response = await _client.GetAsync("/api/test-cross-cutting/exception");

        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);

        var payload = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();

        payload.Should().NotBeNull();
        payload!.Error.Code.Should().Be(ApiErrorCodes.InternalServerError);
        payload.Error.Message.Should().Be("An unexpected error occurred.");
        payload.Error.Details.Should().BeEmpty();
    }

    [Fact]
    public async Task HealthEndpoint_Should_Return_Wrapped_Utc_Response()
    {
        var response = await _client.GetAsync("/api/health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var payload = await response.Content.ReadFromJsonAsync<ApiResponse<HealthResponse>>();

        payload.Should().NotBeNull();
        payload!.Data.Status.Should().Be("ok");
        payload.Data.TimestampUtc.Kind.Should().Be(DateTimeKind.Utc);
    }

    public sealed class TestApiFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.ConfigureAppConfiguration((_, configurationBuilder) =>
            {
                configurationBuilder.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["DevelopmentAdmin:AutoSeed"] = "false"
                });
            });
            builder.ConfigureServices(services =>
            {
                services.AddControllers()
                    .AddApplicationPart(typeof(TestCrossCuttingController).Assembly);

                services.AddScoped<IValidator<TestValidationRequest>, TestValidationRequestValidator>();
            });
        }
    }
}

[Route("api/test-cross-cutting")]
public sealed class TestCrossCuttingController : ApiControllerBase
{
    [HttpPost("validation")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public ActionResult<ApiResponse<object>> Validate(TestValidationRequest request)
    {
        return Ok(new ApiResponse<object>
        {
            Data = new
            {
                request.Name
            }
        });
    }

    [HttpGet("exception")]
    public IActionResult ThrowUnhandledException()
    {
        throw new InvalidOperationException("Boom.");
    }
}

public sealed class TestValidationRequest
{
    public string Name { get; init; } = string.Empty;
}

public sealed class TestValidationRequestValidator : AbstractValidator<TestValidationRequest>
{
    public TestValidationRequestValidator()
    {
        RuleFor(request => request.Name)
            .NotEmpty()
            .WithMessage("Name is required.");
    }
}
