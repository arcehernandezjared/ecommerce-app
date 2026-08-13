using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaParqueos.API.Seguridad;
using SistemaParqueos.Dominio.DTOs.Direccion;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.LogicaNegocio.Interfaces;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.API.Controllers;

[ApiController]
[Route("api/direcciones")]
[Authorize(Roles = RolUsuario.Cliente)]
public class DireccionesController : ControllerBase
{
    private readonly IDireccionServicio _servicio;

    public DireccionesController(IDireccionServicio servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<ActionResult<RespuestaApi<List<DireccionDto>>>> Listar()
        => Ok(RespuestaApi<List<DireccionDto>>.Ok(await _servicio.ListarPorClienteAsync(User.ClienteId())));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RespuestaApi<DireccionDto>>> Obtener(int id)
        => Ok(RespuestaApi<DireccionDto>.Ok(await _servicio.ObtenerPorIdAsync(User.ClienteId(), id)));

    [HttpPost]
    public async Task<ActionResult<RespuestaApi<DireccionDto>>> Insertar([FromBody] DireccionCrearDto dto)
    {
        var creado = await _servicio.InsertarAsync(User.ClienteId(), dto);
        return CreatedAtAction(nameof(Obtener), new { id = creado.DireccionId }, RespuestaApi<DireccionDto>.Ok(creado, "Dirección creada correctamente"));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<RespuestaApi<DireccionDto>>> Modificar(int id, [FromBody] DireccionActualizarDto dto)
        => Ok(RespuestaApi<DireccionDto>.Ok(await _servicio.ModificarAsync(User.ClienteId(), id, dto), "Dirección actualizada correctamente"));

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<RespuestaApi<object>>> Eliminar(int id)
    {
        await _servicio.EliminarAsync(User.ClienteId(), id);
        return Ok(RespuestaApi<object>.Ok(new { }, "Dirección eliminada correctamente"));
    }
}
