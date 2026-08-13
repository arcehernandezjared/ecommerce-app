using SistemaParqueos.Dominio.DTOs.Direccion;

namespace SistemaParqueos.LogicaNegocio.Interfaces;

public interface IDireccionServicio
{
    Task<List<DireccionDto>> ListarPorClienteAsync(int clienteId);
    Task<DireccionDto> ObtenerPorIdAsync(int clienteId, int id);
    Task<DireccionDto> InsertarAsync(int clienteId, DireccionCrearDto dto);
    Task<DireccionDto> ModificarAsync(int clienteId, int id, DireccionActualizarDto dto);
    Task EliminarAsync(int clienteId, int id);
}
