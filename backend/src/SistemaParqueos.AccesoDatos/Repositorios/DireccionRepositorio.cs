using Microsoft.EntityFrameworkCore;
using SistemaParqueos.AccesoDatos.Interfaces;
using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.AccesoDatos.Repositorios;

public class DireccionRepositorio : RepositorioBase<Direccion>, IDireccionRepositorio
{
    public DireccionRepositorio(EcommerceDbContext contexto) : base(contexto)
    {
    }

    public async Task<List<Direccion>> ListarPorClienteAsync(int clienteId)
        => await DbSet.Where(x => x.ClienteId == clienteId).AsNoTracking().ToListAsync();
}
