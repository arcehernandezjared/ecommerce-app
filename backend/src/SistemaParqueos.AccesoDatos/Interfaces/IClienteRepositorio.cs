using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.AccesoDatos.Interfaces;

public interface IClienteRepositorio : IRepositorioBase<Cliente>
{
    Task<List<Cliente>> BuscarAsync(string texto);
    Task<Cliente?> ObtenerPorCorreoAsync(string correo);
}
