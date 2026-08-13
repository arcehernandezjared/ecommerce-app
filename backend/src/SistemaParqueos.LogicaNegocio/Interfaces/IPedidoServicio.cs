using SistemaParqueos.Dominio.DTOs.Pedido;

namespace SistemaParqueos.LogicaNegocio.Interfaces;

public interface IPedidoServicio
{
    Task<List<PedidoDto>> ListarPorClienteAsync(int clienteId);
    Task<List<PedidoDto>> ListarTodosAsync();
    Task<PedidoDto> ObtenerPropioAsync(int clienteId, int pedidoId);
    Task<PedidoDto> ObtenerAdminAsync(int pedidoId);
    Task<PedidoDto> CrearDesdeCarritoAsync(int clienteId, PedidoCrearDto dto);
    Task<PedidoDto> CambiarEstadoAsync(int pedidoId, PedidoActualizarEstadoDto dto);
}
