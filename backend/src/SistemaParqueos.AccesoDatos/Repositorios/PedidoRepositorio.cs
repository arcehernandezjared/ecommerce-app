using Microsoft.EntityFrameworkCore;
using SistemaParqueos.AccesoDatos.Interfaces;
using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.AccesoDatos.Repositorios;

public class PedidoRepositorio : RepositorioBase<Pedido>, IPedidoRepositorio
{
    public PedidoRepositorio(EcommerceDbContext contexto) : base(contexto)
    {
    }

    public override async Task<List<Pedido>> ListarAsync()
        => await DbSet
            .Include(p => p.Cliente)
            .Include(p => p.Direccion)
            .Include(p => p.Detalles).ThenInclude(d => d.Producto)
            .AsNoTracking()
            .OrderByDescending(p => p.FechaPedido)
            .ToListAsync();

    public override async Task<Pedido?> ObtenerPorIdAsync(int id) => await ObtenerConDetalleAsync(id);

    public async Task<List<Pedido>> ListarPorClienteAsync(int clienteId)
        => await DbSet
            .Include(p => p.Direccion)
            .Include(p => p.Detalles).ThenInclude(d => d.Producto)
            .Where(p => p.ClienteId == clienteId)
            .AsNoTracking()
            .OrderByDescending(p => p.FechaPedido)
            .ToListAsync();

    public async Task<Pedido?> ObtenerConDetalleAsync(int pedidoId)
        => await DbSet
            .Include(p => p.Cliente)
            .Include(p => p.Direccion)
            .Include(p => p.Detalles).ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(p => p.PedidoId == pedidoId);
}
