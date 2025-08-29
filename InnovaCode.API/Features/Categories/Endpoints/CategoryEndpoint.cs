
using InnovaCode.API.Features.Categories.Requests;
using InnovaCode.API.Features.Categories.Services;
using Microsoft.AspNetCore.Mvc;

namespace InnovaCode.API.Features.Categories.Endpoints;

public static class CategoryEndpoint
{
    public static void AddEndpointCategory(this WebApplication app)
    {
        var group = app.MapGroup("categories")
            .RequireAuthorization()
            .WithTags("Categories");

        /// <summary>
        /// Retorna uma lista paginada de categorias cadastradas.
        /// </summary>
        /// <remarks>
        /// Este endpoint permite recuperar categorias do banco de dados de forma paginada,
        /// utilizando os parâmetros <paramref name="skip"/> e <paramref name="take"/> para controle de paginação.
        /// A injeção de dependência fornece a instância de <see cref="CategoryService"/> para acessar os dados.
        /// </remarks>
        /// <param name="service">Serviço que fornece acesso aos dados das categorias.</param>
        /// <param name="skip">Número de itens a serem ignorados no início da lista (padrão: 0).</param>
        /// <param name="take">Número máximo de itens a serem retornados na consulta (padrão: 50).</param>
        /// <returns>
        /// Retorna uma lista de <see cref="CategoryResponse"/> representando as categorias cadastradas.
        /// Se não houver categorias, retorna um array vazio.
        /// </returns>
        /// <returns>Resposta HTTP indicando o resultado da operação.</returns>
        /// <response code="200">Lista de categorias retornada com sucesso</response>
        group.MapGet("", async (
            [FromServices] CategoryService service,
            [FromQuery] int skip = 0,
            [FromQuery] int take = 50
        ) =>
        {
            var categories = await service.GetCategoriesAsync(skip, take);
            return Results.Ok(categories);
        });

        /// <summary>
        /// Retorna os dados de uma categoria pelo seu ID.
        /// </summary>
        /// <remarks>
        /// Este endpoint permite consultar uma categoria específico utilizando o identificador único (ID).
        /// Caso a categoria não seja encontrada, retorna um status 404 (Not Found) com uma mensagem explicativa.
        /// </remarks>
        /// <param name="service">Serviço responsável pelo acesso e manipulação dos dados da categoria.</param>
        /// <param name="id">Identificador único (GUID) da categoria a ser consultado.</param>
        /// <returns>
        /// Retorna um <see cref="CategoryResponse"/> com os dados da categoria correspondente ao ID fornecido.
        /// </returns>
        /// <returns>Resposta HTTP indicando o resultado da operação.</returns>
        /// <response code="200">Categoria encontrada e retornada com sucesso.</response>
        /// <response code="404">Categoria não encontrada.</response>
        group.MapGet("{id}", async (
            [FromServices] CategoryService service,
            Guid id
        ) =>
        {
            var category = await service.GetCategoryByIdAsync(id);
            if (category is null) return Results.NotFound(new { message = "Categoria não encontrada" });

            return Results.Ok(category);
        });

        /// <summary>
        /// Adiciona uma nova categoria ao banco de dados.
        /// </summary>
        /// <remarks>
        /// Este endpoint recebe um objeto <see cref="CategoryRequest"/> contendo os dados da categoria a ser criada.
        /// O método utiliza o <see cref="CategoryService"/> para persistir a categoria no banco de dados
        /// e retorna o objeto criado com o ID gerado.
        /// </remarks>
        /// <param name="service">Serviço responsável por criar e gerenciar a categoria.</param>
        /// <param name="request">Objeto com os dados da categoria a ser adicionado.</param>
        /// <returns>
        /// Retorna um <see cref="Category"/> com o ID gerado e os dados fornecidos.
        /// </returns>
        /// <returns>Resposta HTTP indicando o resultado da operação.</returns>
        /// <response code="201">Grupo de categoria criada com sucesso</response>
        group.MapPost("", async (
           [FromServices] CategoryService service,
           [FromBody] CategoryRequest request
        ) =>
        {
            var category = await service.CreateAsync(request);
            return Results.Ok(category);
        });

        /// <summary>
        /// Atualiza os dados de uma categoria existente.
        /// </summary>
        /// <remarks>
        /// Este endpoint recebe um objeto <see cref="CategoryEditRequest"/> contendo os novos dados da categoria.  
        /// Caso a categoria não seja encontrada pelo <c>Id</c>, retorna <c>404 NotFound</c>.  
        /// </remarks>
        /// <param name="request">Objeto com os dados a serem atualizados da categoria</param>
        /// <param name="service">Instância de <see cref="CategoryService"/> para acessar a lógica de negócio</param>
        /// <returns>
        /// Retorna <see cref="CategoryResponse"/> atualizado em caso de sucesso.  
        /// </returns>
        /// <returns>Resposta HTTP indicando o resultado da operação.</returns>
        /// <response code="200">Categoria atualizada com sucesso</response>
        /// <response code="404">Categoria não encontrada</response>
        group.MapPut("", async (
         [FromServices] CategoryService service,
         [FromBody] CategoryEditRequest request
        ) =>
        {
            var update = await service.UpdateCategoryGroupAsync(request);
            if (update is null) return Results.NotFound(new { message = "Categoria não encontrada" });

            return Results.Ok(update);
        });

        /// <summary>
        /// Remove uma categoria existente pelo identificador.
        /// </summary>
        /// <remarks>
        /// Este endpoint recebe o <c>Id</c> de uma categoria e tenta removê-la do sistema.  
        /// Caso a categoria não seja encontrada, retorna <c>404 NotFound</c>.  
        /// Em caso de sucesso, retorna <c>204 NoContent</c> sem corpo de resposta.
        /// </remarks>
        /// <param name="id">Identificador único da categoria a ser removida</param>
        /// <param name="service">Instância de <see cref="CategoryService"/> responsável pela lógica de negócio</param>
        /// <returns>Resposta HTTP indicando o resultado da operação.</returns>
        /// <response code="204">Categoria removida com sucesso</response>
        /// <response code="404">Categoria não encontrada</response>
        group.MapDelete("{id}", async (
            [FromServices] CategoryService service,
            Guid id
        ) =>
        {
            var deleted = await service.DeleteCategoryAsync(id);
            if (!deleted) return Results.NotFound(new { message = "Categoria não encontrada" });

            return Results.NoContent();
        });
    }
}
