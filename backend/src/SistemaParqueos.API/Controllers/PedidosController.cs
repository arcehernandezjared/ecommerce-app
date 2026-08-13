using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaParqueos.API.Seguridad;
using SistemaParqueos.Dominio.DTOs.Pedido;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.LogicaNegocio.Interfaces;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.API.Controllers;

[ApiController]
[Route("api/pedidos")]
[Authorize]
public class PedidosController : ControllerBase
{
    private readonly IPedidoServicio _servicio;

    public PedidosController(IPedidoServicio servicio)
    {
        _servicio = servicio;
    }

    [HttpGet("mis-pedidos")]
    [Authorize(Roles = RolUsuario.Cliente)]
    public async Task<ActionResult<RespuestaApi<List<PedidoDto>>>> ListarPropios()
        => Ok(RespuestaApi<List<PedidoDto>>.Ok(await _servicio.ListarPorClienteAsync(User.ClienteId())));

    [HttpGet("mis-pedidos/{id:int}")]
    [Authorize(Roles = RolUsuario.Cliente)]
    public async Task<ActionResult<RespuestaApi<PedidoDto>>> ObtenerPropio(int id)
        => Ok(RespuestaApi<PedidoDto>.Ok(await _servicio.ObtenerPropioAsync(User.ClienteId(), id)));

    [HttpPost]
    [Authorize(Roles = RolUsuario.Cliente)]
    public async Task<ActionResult<RespuestaApi<PedidoDto>>> Crear([FromBody] PedidoCrearDto dto)
    {
        var creado = await _servicio.CrearDesdeCarritoAsync(User.ClienteId(), dto);
        return CreatedAtAction(nameof(ObtenerPropio), new { id = creado.PedidoId }, RespuestaApi<PedidoDto>.Ok(creado, "Pedido creado correctamente"));
    }

    [HttpGet]
    [Authorize(Roles = RolUsuario.Admin)]
    public async Task<ActionResult<RespuestaApi<List<PedidoDto>>>> ListarTodos()
        => Ok(RespuestaApi<List<PedidoDto>>.Ok(await _servicio.ListarTodosAsync()));

    [HttpGet("{id:int}")]
    [Authorize(Roles = RolUsuario.Admin)]
    public async Task<ActionResult<RespuestaApi<PedidoDto>>> ObtenerAdmin(int id)
        => Ok(RespuestaApi<PedidoDto>.Ok(await _servicio.ObtenerAdminAsync(id)));

    [HttpPut("{id:int}/estado")]
    [Authorize(Roles = RolUsuario.Admin)]
    public async Task<ActionResult<RespuestaApi<PedidoDto>>> CambiarEstado(int id, [FromBody] PedidoActualizarEstadoDto dto)
        => Ok(RespuestaApi<PedidoDto>.Ok(await _servicio.CambiarEstadoAsync(id, dto), "Estado del pedido actualizado"));
}
