using DotNetEnv;
using InnovaCode.API.DependencyInjection;
using InnovaCode.API.Features.Companies.Endpoints;
using InnovaCode.Data.Extensions;
using Microsoft.OpenApi.Models;

var env = Env.Load("../.env");

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Innova Code Tech API",
        Version = "v1",
        Description = "API desenvolvida para gerenciamento e integração dos serviços da Innova Code Tech 🚀",
        Contact = new OpenApiContact
        {
            Name = "Innova Code Tech",
            Url = new Uri("https://innovacodetech.com.br"),
            Email = "vittor.sdbr@gmail.com"
        },
        License = new OpenApiLicense
        {
            Name = "MIT License",
            Url = new Uri("https://opensource.org/licenses/MIT")
        }
    });
});

builder.Services
    .AddEntityFramework()
    .AddApplicationServices()
    .AddRepositories();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API V1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

// Endpoints
app.AddEndpointCompany();

app.Run();
