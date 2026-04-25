using Microsoft.Extensions.DependencyInjection;

namespace JiuJitsuAcademyMembershipApp.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApiLayer(this IServiceCollection services)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();

        return services;
    }
}
