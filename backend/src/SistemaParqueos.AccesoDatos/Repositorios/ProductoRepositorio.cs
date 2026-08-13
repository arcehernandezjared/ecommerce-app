using Microsoft.EntityFrameworkCore;
using SistemaParqueos.AccesoDatos.Interfaces;
using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.AccesoDatos.Repositorios;

public class ProductoRepositorio : RepositorioBase<Producto>, IProductoRepositorio
{
    public ProductoRepositorio(EcommerceDbContext contexto) : base(contexto)
    {
    }

    public override async Task<List<Producto>> ListarAsync()
        => await DbSet.Include(p => p.Categoria).AsNoTracking().ToListAsync();

    public override async Task<Producto?> ObtenerPorIdAsync(int id)
        => await DbSet.Include(p => p.Categoria).FirstOrDefaultAsync(p => p.ProductoId == id);

    public async Task<List<Producto>> BuscarAsync(string? texto, int? categoriaId)
    {
        var query = DbSet.Include(p => p.Categoria).AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(texto))
            query = query.Where(p => p.Nombre.Contains(texto) || p.Descripcion!.Contains(texto) || p.Sku.Contains(texto));

        if (categoriaId.HasValue)
            query = query.Where(p => p.CategoriaId == categoriaId.Value);

        return await query.ToListAsync();
    }
}
