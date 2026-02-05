using System.Net;
using System.Text.Json;
using ClientesApi.DTOs;

namespace ClientesApi.Middlewares;

public class AuthenticationMiddleware
{
    private const string ApiKeyHeader = "X-API-Key";
    private const string ApiKeyValue = "chave-secreta-demo";

    private readonly RequestDelegate _next;

    public AuthenticationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Headers.TryGetValue(ApiKeyHeader, out var extractedKey) ||
            extractedKey != ApiKeyValue)
        {
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            context.Response.ContentType = "application/json";

            var response = new ErrorResponse((int)HttpStatusCode.Unauthorized, "Acesso nao autorizado. Informe o header 'X-API-Key' com a chave correta.");

            await context.Response.WriteAsJsonAsync(response);
            return;
        }

        await _next(context);
    }
}
