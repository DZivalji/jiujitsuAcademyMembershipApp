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
    .AddApiLayer(builder.Configuration)
    .AddApiAuthentication(builder.Configuration)
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseHttpsRedirection();
if (app.Environment.IsDevelopment())
{
    app.UseCors(JiuJitsuAcademyMembershipApp.Api.Extensions.ServiceCollectionExtensions.FrontendClientCorsPolicy);
}
app.UseHttpLogging();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/", () => Results.Redirect("/api/health"));
app.MapControllers();

await app.SeedDevelopmentAdminAsync();

app.Run();

public partial class Program;
