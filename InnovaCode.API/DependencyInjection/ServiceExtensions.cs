using InnovaCode.API.Features.Companies.Services;

namespace InnovaCode.API.DependencyInjection;

public static class ServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<CompanyService>();

        return services;
    }
}
