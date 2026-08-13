using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.AccesoDatos.Interfaces;

public interface IProductoRepositorio : IRepositorioBase<Producto>
{
    Task<List<Producto>> BuscarAsync(string? texto, int? categoriaId);
}
