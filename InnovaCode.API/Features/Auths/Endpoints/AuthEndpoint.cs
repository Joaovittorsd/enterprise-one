using InnovaCode.API.Features.Auths.Requests;
using InnovaCode.API.Features.Auths.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace InnovaCode.API.Features.Auths.Endpoints;

public static class AuthEndpoint
{
    public static void AddAuthEndpoint(this WebApplication app)
    {
        var group = app.MapGroup("auth")
            .WithTags("Authentication");

        /// <summary>
        /// Autentica um usuário e retorna um token JWT.
        /// </summary>
        /// <remarks>
        /// Este endpoint valida o username e a senha fornecidos.
        /// Em caso de sucesso, retorna um token JWT que deve ser usado nos demais endpoints protegidos.
        /// </remarks>
        /// <param name="request">Objeto <see cref="LoginRequest"/> contendo username e password.</param>
        /// <param name="tokenService">Serviço responsável por gerar tokens JWT.</param>
        /// <returns>
        /// Retorna um objeto contendo o token JWT em caso de sucesso.
        /// Retorna 401 Unauthorized em caso de credenciais inválidas.
        /// </returns>
        /// <returns>Resposta HTTP indicando o resultado da operação.</returns>
        /// <response code="200">Autenticação bem-sucedida, token JWT retornado.</response>
        /// <response code="401">Credenciais inválidas.</response>
        group.MapPost("/login", (LoginRequest request, TokenService tokenService) =>
        {
            if (request.Username == "admin" && request.Password == "1234")
            {
                var token = tokenService.GenerateToken(request.Username, "Admin");
                return Results.Ok(new { token });
            }

            return Results.Json(
                new { message = "Credenciais inválidas." },
                statusCode: 401
            );
        })
        .AllowAnonymous();

        /// <summary>
        /// Retorna informações sobre o usuário autenticado.
        /// </summary>
        /// <remarks>
        /// Este endpoint requer autenticação via JWT.
        /// O token deve ser enviado no header Authorization no formato: Bearer {token}.
        /// </remarks>
        /// <param name="user">Objeto <see cref="ClaimsPrincipal"/> representando o usuário autenticado.</param>
        /// <returns>Retorna o username e o role do usuário autenticado.</returns>
        /// <returns>Resposta HTTP indicando o resultado da operação.</returns>
        /// <response code="200">Informações do usuário retornadas com sucesso.</response>
        /// <response code="401">Não autorizado, token ausente ou inválido.</response>
        group.MapGet("/me", [Authorize] (ClaimsPrincipal user) =>
        {
            return Results.Ok(new
            {
                Username = user.Identity?.Name,
                Role = user.FindFirst(ClaimTypes.Role)?.Value
            });
        });
    }
}
