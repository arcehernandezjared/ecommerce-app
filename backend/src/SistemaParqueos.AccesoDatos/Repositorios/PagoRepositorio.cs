using Microsoft.EntityFrameworkCore;
using SistemaParqueos.AccesoDatos.Interfaces;
using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.AccesoDatos.Repositorios;

public class PagoRepositorio : RepositorioBase<Pago>, IPagoRepositorio
{
    public PagoRepositorio(EcommerceDbContext contexto) : base(contexto)
    {
    }

    public async Task<List<Pago>> ListarPorPedidoAsync(int pedidoId)
        => await DbSet.Where(x => x.PedidoId == pedidoId).AsNoTracking().ToListAsync();
}
