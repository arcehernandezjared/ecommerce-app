using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.AccesoDatos.Interfaces;

public interface ICarritoRepositorio : IRepositorioBase<Carrito>
{
    Task<Carrito?> ObtenerPorClienteAsync(int clienteId);
}
