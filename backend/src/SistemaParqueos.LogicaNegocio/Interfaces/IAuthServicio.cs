using SistemaParqueos.Dominio.DTOs.Auth;

namespace SistemaParqueos.LogicaNegocio.Interfaces;

public interface IAuthServicio
{
    Task<AuthRespuestaDto> RegistrarAsync(RegistroDto dto);
    Task<AuthRespuestaDto> LoginAsync(LoginDto dto);
}
