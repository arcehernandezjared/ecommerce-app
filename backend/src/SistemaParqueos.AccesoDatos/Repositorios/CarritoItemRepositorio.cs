using Microsoft.EntityFrameworkCore;
using SistemaParqueos.AccesoDatos.Interfaces;
using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.AccesoDatos.Repositorios;

public class CarritoItemRepositorio : RepositorioBase<CarritoItem>, ICarritoItemRepositorio
{
    public CarritoItemRepositorio(EcommerceDbContext contexto) : base(contexto)
    {
    }

    public async Task<CarritoItem?> ObtenerPorCarritoYProductoAsync(int carritoId, int productoId)
        => await DbSet.FirstOrDefaultAsync(x => x.CarritoId == carritoId && x.ProductoId == productoId);
}
