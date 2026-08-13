using SistemaParqueos.Dominio.DTOs.Cliente;

namespace SistemaParqueos.LogicaNegocio.Interfaces;

public interface IClienteServicio
{
    Task<List<ClienteDto>> ListarAsync();
    Task<ClienteDto> ObtenerPorIdAsync(int id);
    Task<List<ClienteDto>> BuscarAsync(string texto);
    Task<ClienteDto> ModificarAsync(int id, ClienteActualizarDto dto);
}
