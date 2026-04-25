using JiuJitsuAcademyMembershipApp.Api.Extensions;
using JiuJitsuAcademyMembershipApp.Api.Middleware;
using JiuJitsuAcademyMembershipApp.Application;
using JiuJitsuAcademyMembershipApp.Infrastructure;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.Configure(options =>
{
    options.ActivityTrackingOptions =
        ActivityTrackingOptions.TraceId |
        ActivityTrackingOptions.SpanId |
        ActivityTrackingOptions.ParentId;
});

builder.Services
    .AddApiLayer()
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseHttpsRedirection();
app.UseHttpLogging();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseAuthorization();
app.MapGet("/", () => Results.Redirect("/api/health"));
app.MapControllers();

app.Run();

public partial class Program;
