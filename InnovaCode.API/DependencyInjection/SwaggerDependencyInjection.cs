using Microsoft.OpenApi.Models;

namespace InnovaCode.API.DependencyInjection;

public static class SwaggerDependencyInjection
{
    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Innova Code Tech API",
                Version = "v1",
                Description = "API desenvolvida para gerenciamento e integração dos serviços da Innova Code Tech 🚀",
                Contact = new OpenApiContact
                {
                    Name = "Innova Code Tech",
                    Email = "vittor.sdbr@gmail.com",
                    Url = new Uri("https://innovacodetech.com.br")
                }
            });

            var securityScheme = new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Description = "Insira o token JWT",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            };

            c.AddSecurityDefinition("Bearer", securityScheme);

            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    securityScheme,
                    Array.Empty<string>()
                }
            });
        });

        return services;
    }
}
