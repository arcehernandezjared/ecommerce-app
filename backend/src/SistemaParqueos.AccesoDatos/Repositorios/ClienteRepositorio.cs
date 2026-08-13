using Microsoft.EntityFrameworkCore;
using SistemaParqueos.AccesoDatos.Interfaces;
using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.AccesoDatos.Repositorios;

public class ClienteRepositorio : RepositorioBase<Cliente>, IClienteRepositorio
{
    public ClienteRepositorio(EcommerceDbContext contexto) : base(contexto)
    {
    }

    public async Task<List<Cliente>> BuscarAsync(string texto)
        => await DbSet
            .Where(x => x.Nombre.Contains(texto) || x.Apellidos.Contains(texto) || x.Correo.Contains(texto))
            .AsNoTracking()
            .ToListAsync();

    public async Task<Cliente?> ObtenerPorCorreoAsync(string correo)
        => await DbSet.FirstOrDefaultAsync(x => x.Correo == correo);
}
