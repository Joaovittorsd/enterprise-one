using DotNetEnv;
using InnovaCode.API.DependencyInjection;
using InnovaCode.API.Features.Auths.Endpoints;
using InnovaCode.API.Features.Categories.Endpoints;
using InnovaCode.API.Features.CategoryGroups.Endpoints;
using InnovaCode.API.Features.Companies.Endpoints;
using InnovaCode.Data.Extensions;

var builder = WebApplication.CreateBuilder(args);

var env = Env.Load("../.env");

builder.Services
    .AddEntityFramework()
    .AddApplicationServices()
    .AddRepositories()
    .AddJwtAuthentication(builder.Configuration)
    .AddSwaggerDocumentation()
    .AddAuthorization();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "InnovaCode.API v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.AddAuthEndpoint();
app.AddEndpointCompany();
app.AddEndpointCategoryGroup();
app.AddEndpointCategory();

app.Run();