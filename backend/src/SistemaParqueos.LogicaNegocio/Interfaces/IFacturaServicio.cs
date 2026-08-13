using SistemaParqueos.Dominio.DTOs.Factura;

namespace SistemaParqueos.LogicaNegocio.Interfaces;

public interface IFacturaServicio
{
    Task<FacturaDto> ObtenerPorPedidoAsync(int clienteId, int pedidoId);
    Task<FacturaDto> ObtenerPorPedidoAdminAsync(int pedidoId);
}
