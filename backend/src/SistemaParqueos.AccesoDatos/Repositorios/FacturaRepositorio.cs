using Microsoft.EntityFrameworkCore;
using SistemaParqueos.AccesoDatos.Interfaces;
using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.AccesoDatos.Repositorios;

public class FacturaRepositorio : RepositorioBase<Factura>, IFacturaRepositorio
{
    public FacturaRepositorio(EcommerceDbContext contexto) : base(contexto)
    {
    }

    public async Task<Factura?> ObtenerPorPedidoAsync(int pedidoId)
        => await DbSet.AsNoTracking().FirstOrDefaultAsync(x => x.PedidoId == pedidoId);
}
