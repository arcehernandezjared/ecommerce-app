using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaParqueos.API.Seguridad;
using SistemaParqueos.Dominio.DTOs.Carrito;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.LogicaNegocio.Interfaces;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.API.Controllers;

[ApiController]
[Route("api/carrito")]
[Authorize(Roles = RolUsuario.Cliente)]
public class CarritoController : ControllerBase
{
    private readonly ICarritoServicio _servicio;

    public CarritoController(ICarritoServicio servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<ActionResult<RespuestaApi<CarritoDto>>> Obtener()
        => Ok(RespuestaApi<CarritoDto>.Ok(await _servicio.ObtenerAsync(User.ClienteId())));

    [HttpPost("items")]
    public async Task<ActionResult<RespuestaApi<CarritoDto>>> AgregarItem([FromBody] CarritoAgregarItemDto dto)
        => Ok(RespuestaApi<CarritoDto>.Ok(await _servicio.AgregarItemAsync(User.ClienteId(), dto), "Producto agregado al carrito"));

    [HttpPut("items/{id:int}")]
    public async Task<ActionResult<RespuestaApi<CarritoDto>>> ActualizarItem(int id, [FromBody] CarritoActualizarItemDto dto)
        => Ok(RespuestaApi<CarritoDto>.Ok(await _servicio.ActualizarItemAsync(User.ClienteId(), id, dto), "Carrito actualizado"));

    [HttpDelete("items/{id:int}")]
    public async Task<ActionResult<RespuestaApi<CarritoDto>>> EliminarItem(int id)
        => Ok(RespuestaApi<CarritoDto>.Ok(await _servicio.EliminarItemAsync(User.ClienteId(), id), "Producto eliminado del carrito"));

    [HttpDelete]
    public async Task<ActionResult<RespuestaApi<CarritoDto>>> Vaciar()
        => Ok(RespuestaApi<CarritoDto>.Ok(await _servicio.VaciarAsync(User.ClienteId()), "Carrito vaciado"));
}
