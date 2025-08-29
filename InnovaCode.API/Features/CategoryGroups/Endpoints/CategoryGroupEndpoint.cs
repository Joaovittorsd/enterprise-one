using InnovaCode.API.Features.CategoryGroups.Requests;
using InnovaCode.API.Features.CategoryGroups.Services;
using Microsoft.AspNetCore.Mvc;

namespace InnovaCode.API.Features.CategoryGroups.Endpoints;

public static class CategoryEndpoint
{
    public static void AddEndpointCategoryGroup(this WebApplication app)
    {
        var group = app.MapGroup("category-groups")
            .RequireAuthorization()
            .WithTags("Category Groups");

        /// <summary>
        /// Retorna uma lista paginada de grupos de categorias cadastradas.
        /// </summary>
        /// <remarks>
        /// Este endpoint permite recuperar grupos de categorias do banco de dados de forma paginada,
        /// utilizando os parâmetros <paramref name="skip"/> e <paramref name="take"/> para controle de paginação.
        /// A injeção de dependência fornece a instância de <see cref="CategoryGroupService"/> para acessar os dados.
        /// </remarks>
        /// <param name="service">Serviço que fornece acesso aos dados dos grupos de categorias.</param>
        /// <param name="skip">Número de itens a serem ignorados no início da lista (padrão: 0).</param>
        /// <param name="take">Número máximo de itens a serem retornados na consulta (padrão: 50).</param>
        /// <returns>
        /// Retorna uma lista de <see cref="CategoryGroupResponse"/> representando os grupos de categorias cadastradas.
        /// Se não houver grupos de categorias, retorna um array vazio.
        /// </returns>
        /// <returns>Resposta HTTP indicando o resultado da operação.</returns>
        /// <response code="200">Lista de grupos de categorias retornado com sucesso</response>
        group.MapGet("", async (
            [FromServices] CategoryGroupService service,
            [FromQuery] int skip = 0,
            [FromQuery] int take = 50
        ) =>
        {
            var group = await service.GetCategoryGroupsAsync(skip, take);
            return Results.Ok(group);
        });

        /// <summary>
        /// Retorna os dados de um grupo de categoria pelo seu ID.
        /// </summary>
        /// <remarks>
        /// Este endpoint permite consultar um grupo de categoria específico utilizando o identificador único (ID).
        /// Caso o grupo de categoria não seja encontrada, retorna um status 404 (Not Found) com uma mensagem explicativa.
        /// </remarks>
        /// <param name="service">Serviço responsável pelo acesso e manipulação dos dados do grupo de categoria.</param>
        /// <param name="id">Identificador único (GUID) do grupo de categoria a ser consultado.</param>
        /// <returns>
        /// Retorna um <see cref="CategoryGroupResponse"/> com os dados do grupo de categoria correspondente ao ID fornecido.
        /// </returns>
        /// <returns>Resposta HTTP indicando o resultado da operação.</returns>
        /// <response code="200">Grupo de categoria encontrada e retornada com sucesso.</response>
        /// <response code="404">Grupo de categoria não encontrada.</response>
        group.MapGet("{id}", async (
            [FromServices] CategoryGroupService service,
            Guid id
        ) =>
        {
            var group = await service.GetCategoryGroupByIdAsync(id);
            if (group is null) return Results.NotFound(new { message = "Grupo de categoria não encontrada" });

            return Results.Ok(group);
        });

        /// <summary>
        /// Adiciona um novo grupo de categoria ao banco de dados.
        /// </summary>
        /// <remarks>
        /// Este endpoint recebe um objeto <see cref="CategoryGroupRequest"/> contendo os dados do grupo de categoria a ser criada.
        /// O método utiliza o <see cref="CategoryService"/> para persistir o grupo de categoria no banco de dados
        /// e retorna o objeto criado com o ID gerado.
        /// </remarks>
        /// <param name="service">Serviço responsável por criar e gerenciar grupos de categoria.</param>
        /// <param name="request">Objeto com os dados do grupo de categoria a ser adicionado.</param>
        /// <returns>
        /// Retorna um <see cref="CategoryGroup"/> com o ID gerado e os dados fornecidos.
        /// </returns>
        /// <returns>Resposta HTTP indicando o resultado da operação.</returns>
        /// <response code="201">Grupo de categoria criada com sucesso</response>
        group.MapPost("", async (
           [FromServices] CategoryGroupService service,
           [FromBody] CategoryGroupRequest request
        ) =>
        {
            var group = await service.CreateAsync(request);
            return Results.Ok(group);
        });

        /// <summary>
        /// Atualiza os dados de um grupo de categoria existente.
        /// </summary>
        /// <remarks>
        /// Este endpoint recebe um objeto <see cref="CategoryGroupEditRequest"/> contendo os novos dados do grupo de categoria.  
        /// Caso o grupo de categoria não seja encontrada pelo <c>Id</c>, retorna <c>404 NotFound</c>.  
        /// </remarks>
        /// <param name="request">Objeto com os dados a serem atualizados do grupo de categoria</param>
        /// <param name="service">Instância de <see cref="CategoryGroupService"/> para acessar a lógica de negócio</param>
        /// <returns>
        /// Retorna <see cref="CategoryGroupResponse"/> atualizado em caso de sucesso.  
        /// </returns>
        /// <returns>Resposta HTTP indicando o resultado da operação.</returns>
        /// <response code="200">Grupo de categoria atualizada com sucesso</response>
        /// <response code="404">Grupo de categoria não encontrada</response>
        group.MapPut("", async (
         [FromServices] CategoryGroupService service,
         [FromBody] CategoryGroupEditRequest request
        ) =>
        {
            var update = await service.UpdateCategoryGroupAsync(request);
            if (update is null) return Results.NotFound(new { message = "Grupo de categoria não encontrada" });

            return Results.Ok(update);
        });

        /// <summary>
        /// Remove um Grupo de categoria existente pelo identificador.
        /// </summary>
        /// <remarks>
        /// Este endpoint recebe o <c>Id</c> de um grupo de categoria e tenta removê-la do sistema.  
        /// Caso o grupo de categoria não seja encontrada, retorna <c>404 NotFound</c>.  
        /// Em caso de sucesso, retorna <c>204 NoContent</c> sem corpo de resposta.
        /// </remarks>
        /// <param name="id">Identificador único do grupo de categoria a ser removida</param>
        /// <param name="service">Instância de <see cref="CategoryGroupService"/> responsável pela lógica de negócio</param>
        /// <returns>Resposta HTTP indicando o resultado da operação.</returns>
        /// <response code="204">Grupo de categoria removida com sucesso</response>
        /// <response code="404">Grupo de categoria não encontrada</response>
        group.MapDelete("{id}", async (
            [FromServices] CategoryGroupService service,
            Guid id
        ) =>
        {
            var deleted = await service.DeleteCategoryGroupAsync(id);
            if (!deleted) return Results.NotFound(new { message = "Grupo de categoria não encontrada" });

            return Results.NoContent();
        });
    }
}
