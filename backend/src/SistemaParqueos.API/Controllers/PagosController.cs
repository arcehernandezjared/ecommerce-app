using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaParqueos.API.Seguridad;
using SistemaParqueos.Dominio.DTOs.Pago;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.LogicaNegocio.Interfaces;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.API.Controllers;

[ApiController]
[Route("api/pagos")]
[Authorize]
public class PagosController : ControllerBase
{
    private readonly IPagoServicio _servicio;
    private readonly IPedidoServicio _pedidoServicio;

    public PagosController(IPagoServicio servicio, IPedidoServicio pedidoServicio)
    {
        _servicio = servicio;
        _pedidoServicio = pedidoServicio;
    }

    [HttpPost]
    [Authorize(Roles = RolUsuario.Cliente)]
    public async Task<ActionResult<RespuestaApi<PagoDto>>> ProcesarPago([FromBody] PagoCrearDto dto)
        => Ok(RespuestaApi<PagoDto>.Ok(await _servicio.ProcesarPagoAsync(User.ClienteId(), dto), "Pago procesado correctamente"));

    [HttpGet("pedido/{pedidoId:int}")]
    public async Task<ActionResult<RespuestaApi<List<PagoDto>>>> ListarPorPedido(int pedidoId)
    {
        if (!User.IsInRole(RolUsuario.Admin))
            await _pedidoServicio.ObtenerPropioAsync(User.ClienteId(), pedidoId);

        return Ok(RespuestaApi<List<PagoDto>>.Ok(await _servicio.ListarPorPedidoAsync(pedidoId)));
    }
}
