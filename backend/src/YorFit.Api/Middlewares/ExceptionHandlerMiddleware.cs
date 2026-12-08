using System.Net;
using System.Text.Json;
using YorFit.Api.DTOs;
using YorFit.Application.Exceptions;
using YorFit.Domain.Exceptions;

namespace YorFit.Api.Middlewares;

public sealed class ExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlerMiddleware> _logger;

    public ExceptionHandlerMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlerMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await ManejarExcepcion(context, ex);
        }
    }

    private Task ManejarExcepcion(HttpContext context, Exception exception)
    {
        HttpStatusCode httpStatusCode = HttpStatusCode.InternalServerError;
        object data;
        switch (exception)
        {
            case BusinessRuleException businessRuleException:
                httpStatusCode = HttpStatusCode.BadRequest;
                data = new { message = businessRuleException.Message };
                break;
            case NotFoundException:
                httpStatusCode = HttpStatusCode.NotFound;
                data = new
                {
                    message = "No se encontró el elemento solicitado."
                };
                break;
            default:
                _logger.LogError(exception, "Unhandled exception while processing an API request.");
                data = new
                {
                    message = "Ocurrió un error interno."
                };
                break;
        }

        context.Response.StatusCode = (int)httpStatusCode;
        context.Response.ContentType = "application/json; charset=utf-8";
        return JsonSerializer.SerializeAsync(
            context.Response.Body,
            new ApiResponse<object>(false, data),
            new JsonSerializerOptions(JsonSerializerDefaults.Web),
            context.RequestAborted);
    }
}

public static class ExceptionHandlerMiddlewareExtensions
{
    public static IApplicationBuilder UseManejadorExcepciones(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ExceptionHandlerMiddleware>();
    }
}