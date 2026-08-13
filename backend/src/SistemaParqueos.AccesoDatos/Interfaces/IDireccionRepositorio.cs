using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.AccesoDatos.Interfaces;

public interface IDireccionRepositorio : IRepositorioBase<Direccion>
{
    Task<List<Direccion>> ListarPorClienteAsync(int clienteId);
}
