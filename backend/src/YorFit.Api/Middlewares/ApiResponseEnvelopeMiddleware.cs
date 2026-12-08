using System.Text.Json;
using YorFit.Api.DTOs;

namespace YorFit.Api.Middlewares;

public sealed class ApiResponseEnvelopeMiddleware(RequestDelegate next)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Path.StartsWithSegments("/api"))
        {
            await next(context);
            return;
        }

        var originalBody = context.Response.Body;
        await using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        try
        {
            await next(context);
        }
        finally
        {
            context.Response.Body = originalBody;
        }

        if (context.Response.StatusCode == StatusCodes.Status204NoContent)
            return;

        if (responseBody.Length > 0 &&
            !EsContenidoJson(context.Response.ContentType))
        {
            responseBody.Position = 0;
            await responseBody.CopyToAsync(originalBody, context.RequestAborted);
            return;
        }

        object? data = null;
        if (responseBody.Length > 0)
        {
            responseBody.Position = 0;
            using var document = await JsonDocument.ParseAsync(
                responseBody,
                cancellationToken: context.RequestAborted);
            var root = document.RootElement;

            if (EsRespuestaEnvolvente(root))
            {
                responseBody.Position = 0;
                context.Response.ContentLength = responseBody.Length;
                await responseBody.CopyToAsync(originalBody, context.RequestAborted);
                return;
            }

            data = context.Response.StatusCode is >= 200 and < 300
                ? root.Clone()
                : CrearDatosError(root, context.Response.StatusCode);
        }
        else if (context.Response.StatusCode is < 200 or >= 300)
        {
            data = new { message = MensajeError(context.Response.StatusCode) };
        }

        context.Response.ContentType = "application/json; charset=utf-8";
        context.Response.ContentLength = null;
        await JsonSerializer.SerializeAsync(
            originalBody,
            new ApiResponse<object?>(
                context.Response.StatusCode is >= 200 and < 300,
                data),
            JsonOptions,
            context.RequestAborted);
    }

    private static bool EsContenidoJson(string? contentType) =>
        contentType?.StartsWith("application/json", StringComparison.OrdinalIgnoreCase) == true ||
        contentType?.StartsWith("application/problem+json", StringComparison.OrdinalIgnoreCase) == true;

    private static bool EsRespuestaEnvolvente(JsonElement root) =>
        root.ValueKind == JsonValueKind.Object &&
        root.TryGetProperty("success", out _) &&
        root.TryGetProperty("data", out _);

    private static object CrearDatosError(JsonElement root, int statusCode)
    {
        if (root.ValueKind == JsonValueKind.Object &&
            root.TryGetProperty("message", out var existingMessage) &&
            existingMessage.ValueKind == JsonValueKind.String)
            return root.Clone();

        var message = root.ValueKind == JsonValueKind.String
            ? root.GetString() ?? MensajeError(statusCode)
            : ObtenerPropiedadTexto(root, "detail") ??
              ObtenerPropiedadTexto(root, "title") ??
              MensajeError(statusCode);

        if (root.ValueKind == JsonValueKind.Object)
            return new { message, details = root.Clone() };

        return new { message };
    }

    private static string? ObtenerPropiedadTexto(JsonElement element, string propertyName) =>
        element.ValueKind == JsonValueKind.Object &&
        element.TryGetProperty(propertyName, out var property) &&
        property.ValueKind == JsonValueKind.String
            ? property.GetString()
            : null;

    private static string MensajeError(int statusCode) => statusCode switch
    {
        StatusCodes.Status400BadRequest => "La solicitud no es válida.",
        StatusCodes.Status401Unauthorized => "No autenticado o credenciales inválidas.",
        StatusCodes.Status403Forbidden => "No tiene permisos para realizar esta acción.",
        StatusCodes.Status404NotFound => "No se encontró el recurso solicitado.",
        StatusCodes.Status409Conflict => "La solicitud entra en conflicto con el estado actual.",
        >= StatusCodes.Status500InternalServerError => "Ocurrió un error interno.",
        _ => "La solicitud no pudo completarse."
    };
}
