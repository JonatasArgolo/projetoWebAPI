using System.Net;
using System.Text.Json;

namespace projetoWebAPI.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (InvalidOperationException ex)
        {
            // 400 Bad Request error
            await TratarExcecaoAsync(context, HttpStatusCode.BadRequest, ex.Message);
        }
        catch (Exception)
        {   
            // 500 Internal server error
            await TratarExcecaoAsync(context, HttpStatusCode.InternalServerError, "Ocorreu um erro interno no servidor.");
        }
    }

    private static async Task TratarExcecaoAsync(HttpContext context, HttpStatusCode statusCode, string mensagem)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var resposta = JsonSerializer.Serialize(new
        {
            status = (int)statusCode,
            erro = mensagem
        });

        await context.Response.WriteAsync(resposta);
    }
}
