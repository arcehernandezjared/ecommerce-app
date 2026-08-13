using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.AccesoDatos.Interfaces;

public interface IFacturaRepositorio : IRepositorioBase<Factura>
{
    Task<Factura?> ObtenerPorPedidoAsync(int pedidoId);
}
