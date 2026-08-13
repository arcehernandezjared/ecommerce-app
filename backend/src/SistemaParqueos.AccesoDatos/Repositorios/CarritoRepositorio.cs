using Microsoft.EntityFrameworkCore;
using SistemaParqueos.AccesoDatos.Interfaces;
using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.AccesoDatos.Repositorios;

public class CarritoRepositorio : RepositorioBase<Carrito>, ICarritoRepositorio
{
    public CarritoRepositorio(EcommerceDbContext contexto) : base(contexto)
    {
    }

    public async Task<Carrito?> ObtenerPorClienteAsync(int clienteId)
        => await DbSet
            .Include(c => c.Items).ThenInclude(i => i.Producto)
            .FirstOrDefaultAsync(c => c.ClienteId == clienteId);
}
