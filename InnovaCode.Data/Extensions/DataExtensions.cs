using Microsoft.EntityFrameworkCore;
using InnovaCode.Data.Context;
using Microsoft.Extensions.DependencyInjection;
using InnovaCode.Core.Models;
using InnovaCode.Data.Repositories;
using InnovaCode.Data.Repositories.Abstractions;

namespace InnovaCode.Data.Extensions;

public static class DataExtensions
{
    public static IServiceCollection AddEntityFramework(this IServiceCollection services)
    {
        services.AddDbContext<AppDbContext>(options =>
        {
            var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING");
            options.UseSqlServer(connectionString)
                    .UseLazyLoadingProxies();
        });

        return services;
    }

    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped(typeof(IRepositoryBase<>), typeof(RepositoryBase<>));
        services.AddScoped<ICompanyRepository, CompanyRepository>();
        services.AddScoped<ICategoryGroupRepository, CategoryGroupRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        return services;
    }
}
