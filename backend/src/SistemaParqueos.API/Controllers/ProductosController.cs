using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaParqueos.Dominio.DTOs.Producto;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.LogicaNegocio.Interfaces;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.API.Controllers;

[ApiController]
[Route("api/productos")]
public class ProductosController : ControllerBase
{
    private readonly IProductoServicio _servicio;

    public ProductosController(IProductoServicio servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<ActionResult<RespuestaApi<List<ProductoDto>>>> Buscar([FromQuery] string? texto, [FromQuery] int? categoriaId)
        => Ok(RespuestaApi<List<ProductoDto>>.Ok(await _servicio.BuscarAsync(texto, categoriaId)));

    [HttpGet("todos")]
    [Authorize(Roles = RolUsuario.Admin)]
    public async Task<ActionResult<RespuestaApi<List<ProductoDto>>>> ListarTodos()
        => Ok(RespuestaApi<List<ProductoDto>>.Ok(await _servicio.ListarAsync(soloActivos: false)));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RespuestaApi<ProductoDto>>> Obtener(int id)
        => Ok(RespuestaApi<ProductoDto>.Ok(await _servicio.ObtenerPorIdAsync(id)));

    [HttpPost]
    [Authorize(Roles = RolUsuario.Admin)]
    public async Task<ActionResult<RespuestaApi<ProductoDto>>> Insertar([FromBody] ProductoCrearDto dto)
    {
        var creado = await _servicio.InsertarAsync(dto);
        return CreatedAtAction(nameof(Obtener), new { id = creado.ProductoId }, RespuestaApi<ProductoDto>.Ok(creado, "Producto creado correctamente"));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = RolUsuario.Admin)]
    public async Task<ActionResult<RespuestaApi<ProductoDto>>> Modificar(int id, [FromBody] ProductoActualizarDto dto)
        => Ok(RespuestaApi<ProductoDto>.Ok(await _servicio.ModificarAsync(id, dto), "Producto actualizado correctamente"));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = RolUsuario.Admin)]
    public async Task<ActionResult<RespuestaApi<object>>> Eliminar(int id)
    {
        await _servicio.EliminarAsync(id);
        return Ok(RespuestaApi<object>.Ok(new { }, "Producto eliminado correctamente"));
    }

    private static readonly string[] ExtensionesImagenPermitidas = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
    private const long TamanoMaximoImagen = 5 * 1024 * 1024;

    [HttpPost("imagen")]
    [Authorize(Roles = RolUsuario.Admin)]
    [RequestSizeLimit(TamanoMaximoImagen)]
    public async Task<ActionResult<RespuestaApi<string>>> SubirImagen(IFormFile archivo)
    {
        if (archivo is null || archivo.Length == 0)
            return BadRequest(RespuestaApi<string>.Fallo("Debe seleccionar un archivo de imagen"));

        if (archivo.Length > TamanoMaximoImagen)
            return BadRequest(RespuestaApi<string>.Fallo("La imagen no puede superar los 5 MB"));

        var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
        if (!ExtensionesImagenPermitidas.Contains(extension))
            return BadRequest(RespuestaApi<string>.Fallo("Formato de imagen no permitido. Use JPG, PNG, WEBP o GIF"));

        var carpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "productos");
        Directory.CreateDirectory(carpeta);

        var nombreArchivo = $"{Guid.NewGuid()}{extension}";
        var rutaCompleta = Path.Combine(carpeta, nombreArchivo);

        using (var stream = new FileStream(rutaCompleta, FileMode.Create))
        {
            await archivo.CopyToAsync(stream);
        }

        var url = $"{Request.Scheme}://{Request.Host}/images/productos/{nombreArchivo}";
        return Ok(RespuestaApi<string>.Ok(url, "Imagen subida correctamente"));
    }
}
