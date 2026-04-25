using JiuJitsuAcademyMembershipApp.Api.Extensions;
using JiuJitsuAcademyMembershipApp.Application;
using JiuJitsuAcademyMembershipApp.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApiLayer()
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapGet("/", () => Results.Redirect("/api/health"));
app.MapControllers();

app.Run();

public partial class Program;
