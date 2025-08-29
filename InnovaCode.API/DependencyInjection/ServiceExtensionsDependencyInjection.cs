using InnovaCode.API.Features.Auths.Services;
using InnovaCode.API.Features.Categories.Services;
using InnovaCode.API.Features.CategoryGroups.Services;
using InnovaCode.API.Features.Companies.Services;

namespace InnovaCode.API.DependencyInjection;

public static class ServiceExtensionsDependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<CompanyService>();
        services.AddScoped<CategoryGroupService>();
        services.AddScoped<CategoryService>();

        services.AddScoped<TokenService>();

        return services;
    }
}
