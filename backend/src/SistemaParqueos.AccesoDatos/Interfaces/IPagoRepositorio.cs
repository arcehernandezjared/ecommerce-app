using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.AccesoDatos.Interfaces;

public interface IPagoRepositorio : IRepositorioBase<Pago>
{
    Task<List<Pago>> ListarPorPedidoAsync(int pedidoId);
}
