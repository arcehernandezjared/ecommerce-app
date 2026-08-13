using System.Net;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SistemaParqueos.Utilitarios;
using SistemaParqueos.Utilitarios.Excepciones;

namespace SistemaParqueos.API.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _siguiente;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate siguiente, ILogger<ExceptionMiddleware> logger)
    {
        _siguiente = siguiente;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _siguiente(context);
        }
        catch (Exception ex)
        {
            await ManejarExcepcionAsync(context, ex);
        }
    }

    private async Task ManejarExcepcionAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";

        var (codigoEstado, respuesta) = ex switch
        {
            NoEncontradoException noEncontrado => (
                HttpStatusCode.NotFound,
                RespuestaApi<object>.Fallo(noEncontrado.Message)),

            ReglaNegocioException reglaNegocio => (
                HttpStatusCode.BadRequest,
                RespuestaApi<object>.Fallo(reglaNegocio.Message, reglaNegocio.Errores)),

            DbUpdateException dbUpdate when EsViolacionDeReferencia(dbUpdate) => (
                HttpStatusCode.BadRequest,
                RespuestaApi<object>.Fallo("No se puede eliminar este registro porque tiene datos relacionados (por ejemplo, carritos, pedidos o facturas asociadas).")),

            DbUpdateException => (
                HttpStatusCode.BadRequest,
                RespuestaApi<object>.Fallo("No se pudo completar la operación: el dato ya existe o viola una restricción de la base de datos.")),

            _ => (
                HttpStatusCode.InternalServerError,
                RespuestaApi<object>.Fallo("Ocurrió un error inesperado en el servidor."))
        };

        if (codigoEstado == HttpStatusCode.InternalServerError)
        {
            _logger.LogError(ex, "Error no controlado procesando {Metodo} {Ruta}", context.Request.Method, context.Request.Path);
        }

        context.Response.StatusCode = (int)codigoEstado;
        await context.Response.WriteAsync(JsonSerializer.Serialize(respuesta, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        }));
    }

    private static bool EsViolacionDeReferencia(DbUpdateException ex)
        => ex.InnerException is SqlException sqlEx && sqlEx.Number == 547;
}
