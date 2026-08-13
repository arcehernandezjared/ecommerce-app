using Microsoft.AspNetCore.Mvc;
using SistemaParqueos.Dominio.DTOs.Auth;
using SistemaParqueos.LogicaNegocio.Interfaces;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthServicio _servicio;

    public AuthController(IAuthServicio servicio)
    {
        _servicio = servicio;
    }

    [HttpPost("registro")]
    public async Task<ActionResult<RespuestaApi<AuthRespuestaDto>>> Registro([FromBody] RegistroDto dto)
        => Ok(RespuestaApi<AuthRespuestaDto>.Ok(await _servicio.RegistrarAsync(dto), "Cuenta creada correctamente"));

    [HttpPost("login")]
    public async Task<ActionResult<RespuestaApi<AuthRespuestaDto>>> Login([FromBody] LoginDto dto)
        => Ok(RespuestaApi<AuthRespuestaDto>.Ok(await _servicio.LoginAsync(dto), "Inicio de sesión exitoso"));
}
