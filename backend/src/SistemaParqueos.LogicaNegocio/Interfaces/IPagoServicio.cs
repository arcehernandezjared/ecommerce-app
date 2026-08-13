using SistemaParqueos.Dominio.DTOs.Pago;

namespace SistemaParqueos.LogicaNegocio.Interfaces;

public interface IPagoServicio
{
    Task<PagoDto> ProcesarPagoAsync(int clienteId, PagoCrearDto dto);
    Task<List<PagoDto>> ListarPorPedidoAsync(int pedidoId);
}
