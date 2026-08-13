using System.Linq.Expressions;

namespace SistemaParqueos.AccesoDatos.Interfaces;

public interface IRepositorioBase<TEntidad> where TEntidad : class
{
    Task<List<TEntidad>> ListarAsync();
    Task<TEntidad?> ObtenerPorIdAsync(int id);
    Task<bool> ExisteAsync(Expression<Func<TEntidad, bool>> predicado);
    Task<TEntidad> InsertarAsync(TEntidad entidad);
    Task ModificarAsync(TEntidad entidad);
    Task EliminarFisicoAsync(TEntidad entidad);
}
