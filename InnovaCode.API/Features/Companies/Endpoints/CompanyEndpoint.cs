using InnovaCode.API.Features.Companies.Mappers;
using InnovaCode.API.Features.Companies.Requests;
using InnovaCode.API.Features.Companies.Services;
using InnovaCode.Core.Models;
using InnovaCode.Data.Repositories;
using InnovaCode.Domain;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace InnovaCode.API.Features.Companies.Endpoints;

public static class CompanyEndpoint
{
    public static void AddEndpointCompany(this WebApplication app)
    {
        var groupBuilder = app.MapGroup("companies")
            .WithTags("Companies");

        /// <summary>
        /// Retorna uma lista paginada de empresas cadastradas.
        /// </summary>
        /// <remarks>
        /// Este endpoint permite recuperar empresas do banco de dados de forma paginada,
        /// utilizando os parâmetros <paramref name="skip"/> e <paramref name="take"/> para controle de paginação.
        /// A injeção de dependência fornece a instância de <see cref="CompanyService"/> para acessar os dados.
        /// </remarks>
        /// <param name="service">Serviço que fornece acesso aos dados das empresas.</param>
        /// <param name="skip">Número de itens a serem ignorados no início da lista (padrão: 0).</param>
        /// <param name="take">Número máximo de itens a serem retornados na consulta (padrão: 50).</param>
        /// <returns>
        /// Retorna uma lista de <see cref="CompanyResponse"/> representando as empresas cadastradas.
        /// Se não houver empresas, retorna um array vazio.
        /// </returns>
        /// <response code="200">Lista de empresas retornada com sucesso</response>
        groupBuilder.MapGet("", async (
            [FromServices] CompanyService service,
            [FromQuery] int skip = 0,
            [FromQuery] int take = 50
        ) =>
        {
            var companies = await service.GetCompaniesAsync(skip, take);
            return Results.Ok(companies);
        });

        /// <summary>
        /// Retorna os dados de uma empresa pelo seu ID.
        /// </summary>
        /// <remarks>
        /// Este endpoint permite consultar uma empresa específica utilizando o identificador único (ID).
        /// Caso a empresa não seja encontrada, retorna um status 404 (Not Found) com uma mensagem explicativa.
        /// </remarks>
        /// <param name="service">Serviço responsável pelo acesso e manipulação dos dados das empresas.</param>
        /// <param name="id">Identificador único (GUID) da empresa a ser consultada.</param>
        /// <returns>
        /// Retorna um <see cref="CompanyResponse"/> com os dados da empresa correspondente ao ID fornecido.
        /// </returns>
        /// <response code="200">Empresa encontrada e retornada com sucesso.</response>
        /// <response code="404">Empresa não encontrada.</response>
        groupBuilder.MapGet("{id}", async (
            [FromServices] CompanyService service, 
            Guid id
        ) =>
        {
            var company = await service.GetCompanyByIdAsync(id);
            if (company is null) return Results.NotFound(new { message = "Empresa não encontrada" });

            return Results.Ok(company);
        });

        /// <summary>
        /// Adiciona uma nova empresa ao banco de dados.
        /// </summary>
        /// <remarks>
        /// Este endpoint recebe um objeto <see cref="CompanyRequest"/> contendo os dados da empresa a ser criada.
        /// O método utiliza o <see cref="CompanyService"/> para persistir a empresa no banco de dados
        /// e retorna o objeto criado com o ID gerado.
        /// </remarks>
        /// <param name="service">Serviço responsável por criar e gerenciar empresas.</param>
        /// <param name="request">Objeto com os dados da empresa a ser adicionada.</param>
        /// <returns>
        /// Retorna um <see cref="Company"/> com o ID gerado e os dados fornecidos.
        /// </returns>
        /// <response code="201">Empresa criada com sucesso</response>
        groupBuilder.MapPost("", async (
            [FromServices] CompanyService service,
            [FromBody] CompanyRequest request
        ) =>
        {
            var company = await service.CreateAsync(request);
            return Results.Ok(company);
        });

        groupBuilder.MapPut("",async (
            [FromServices] CompanyService service,
            [FromBody] CompanyEditRequest request
        ) =>
        {
            var updatedCompany = await service.UpdateCompanyAsync(request);
            if (updatedCompany is null) return Results.NotFound(new { message = "Empresa não encontrada" });

            return Results.Ok(updatedCompany);
        });

        groupBuilder.MapDelete("{id}", async (
            [FromServices] CompanyService service, 
            Guid id
        ) =>
        {
            var deleted = await service.DeleteCompanyAsync(id);
            if (!deleted) return Results.NotFound(new { message = "Empresa não encontrada" });

            return Results.NoContent();

        });
    }
}
