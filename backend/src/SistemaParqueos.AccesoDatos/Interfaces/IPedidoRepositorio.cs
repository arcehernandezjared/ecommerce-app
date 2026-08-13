using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.AccesoDatos.Interfaces;

public interface IPedidoRepositorio : IRepositorioBase<Pedido>
{
    Task<List<Pedido>> ListarPorClienteAsync(int clienteId);
    Task<Pedido?> ObtenerConDetalleAsync(int pedidoId);
}
