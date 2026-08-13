using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SistemaParqueos.AccesoDatos.Interfaces;

namespace SistemaParqueos.AccesoDatos.Repositorios;

public abstract class RepositorioBase<TEntidad> : IRepositorioBase<TEntidad> where TEntidad : class
{
    protected readonly EcommerceDbContext Contexto;
    protected readonly DbSet<TEntidad> DbSet;

    protected RepositorioBase(EcommerceDbContext contexto)
    {
        Contexto = contexto;
        DbSet = contexto.Set<TEntidad>();
    }

    public virtual async Task<List<TEntidad>> ListarAsync() => await DbSet.AsNoTracking().ToListAsync();

    public virtual async Task<TEntidad?> ObtenerPorIdAsync(int id) => await DbSet.FindAsync(id);

    public virtual async Task<bool> ExisteAsync(Expression<Func<TEntidad, bool>> predicado)
        => await DbSet.AnyAsync(predicado);

    public virtual async Task<TEntidad> InsertarAsync(TEntidad entidad)
    {
        DbSet.Add(entidad);
        await Contexto.SaveChangesAsync();
        return entidad;
    }

    public virtual async Task ModificarAsync(TEntidad entidad)
    {
        DbSet.Update(entidad);
        await Contexto.SaveChangesAsync();
    }

    public virtual async Task EliminarFisicoAsync(TEntidad entidad)
    {
        DbSet.Remove(entidad);
        await Contexto.SaveChangesAsync();
    }
}
