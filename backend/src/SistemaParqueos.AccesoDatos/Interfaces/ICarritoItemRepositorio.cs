using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.AccesoDatos.Interfaces;

public interface ICarritoItemRepositorio : IRepositorioBase<CarritoItem>
{
    Task<CarritoItem?> ObtenerPorCarritoYProductoAsync(int carritoId, int productoId);
}
