using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaParqueos.Dominio.DTOs.Categoria;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.LogicaNegocio.Interfaces;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.API.Controllers;

[ApiController]
[Route("api/categorias")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaServicio _servicio;

    public CategoriasController(ICategoriaServicio servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<ActionResult<RespuestaApi<List<CategoriaDto>>>> Listar()
        => Ok(RespuestaApi<List<CategoriaDto>>.Ok(await _servicio.ListarAsync(soloActivas: true)));

    [HttpGet("todas")]
    [Authorize(Roles = RolUsuario.Admin)]
    public async Task<ActionResult<RespuestaApi<List<CategoriaDto>>>> ListarTodas()
        => Ok(RespuestaApi<List<CategoriaDto>>.Ok(await _servicio.ListarAsync(soloActivas: false)));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RespuestaApi<CategoriaDto>>> Obtener(int id)
        => Ok(RespuestaApi<CategoriaDto>.Ok(await _servicio.ObtenerPorIdAsync(id)));

    [HttpPost]
    [Authorize(Roles = RolUsuario.Admin)]
    public async Task<ActionResult<RespuestaApi<CategoriaDto>>> Insertar([FromBody] CategoriaCrearDto dto)
    {
        var creado = await _servicio.InsertarAsync(dto);
        return CreatedAtAction(nameof(Obtener), new { id = creado.CategoriaId }, RespuestaApi<CategoriaDto>.Ok(creado, "Categoría creada correctamente"));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = RolUsuario.Admin)]
    public async Task<ActionResult<RespuestaApi<CategoriaDto>>> Modificar(int id, [FromBody] CategoriaActualizarDto dto)
        => Ok(RespuestaApi<CategoriaDto>.Ok(await _servicio.ModificarAsync(id, dto), "Categoría actualizada correctamente"));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = RolUsuario.Admin)]
    public async Task<ActionResult<RespuestaApi<object>>> Eliminar(int id)
    {
        await _servicio.EliminarAsync(id);
        return Ok(RespuestaApi<object>.Ok(new { }, "Categoría eliminada correctamente"));
    }
}
