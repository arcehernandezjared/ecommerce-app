using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaParqueos.Dominio.DTOs.Cliente;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.LogicaNegocio.Interfaces;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.API.Controllers;

[ApiController]
[Route("api/clientes")]
[Authorize(Roles = RolUsuario.Admin)]
public class ClientesController : ControllerBase
{
    private readonly IClienteServicio _servicio;

    public ClientesController(IClienteServicio servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<ActionResult<RespuestaApi<List<ClienteDto>>>> Listar()
        => Ok(RespuestaApi<List<ClienteDto>>.Ok(await _servicio.ListarAsync()));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RespuestaApi<ClienteDto>>> Obtener(int id)
        => Ok(RespuestaApi<ClienteDto>.Ok(await _servicio.ObtenerPorIdAsync(id)));

    [HttpGet("buscar")]
    public async Task<ActionResult<RespuestaApi<List<ClienteDto>>>> Buscar([FromQuery] string texto)
        => Ok(RespuestaApi<List<ClienteDto>>.Ok(await _servicio.BuscarAsync(texto)));

    [HttpPut("{id:int}")]
    public async Task<ActionResult<RespuestaApi<ClienteDto>>> Modificar(int id, [FromBody] ClienteActualizarDto dto)
        => Ok(RespuestaApi<ClienteDto>.Ok(await _servicio.ModificarAsync(id, dto), "Cliente actualizado correctamente"));
}
