using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaParqueos.API.Seguridad;
using SistemaParqueos.Dominio.DTOs.Factura;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.LogicaNegocio.Interfaces;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.API.Controllers;

[ApiController]
[Route("api/facturas")]
[Authorize]
public class FacturasController : ControllerBase
{
    private readonly IFacturaServicio _servicio;

    public FacturasController(IFacturaServicio servicio)
    {
        _servicio = servicio;
    }

    [HttpGet("pedido/{pedidoId:int}")]
    public async Task<ActionResult<RespuestaApi<FacturaDto>>> ObtenerPorPedido(int pedidoId)
    {
        var factura = User.IsInRole(RolUsuario.Admin)
            ? await _servicio.ObtenerPorPedidoAdminAsync(pedidoId)
            : await _servicio.ObtenerPorPedidoAsync(User.ClienteId(), pedidoId);

        return Ok(RespuestaApi<FacturaDto>.Ok(factura));
    }
}
