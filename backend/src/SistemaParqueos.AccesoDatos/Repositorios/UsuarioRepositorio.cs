using Microsoft.EntityFrameworkCore;
using SistemaParqueos.AccesoDatos.Interfaces;
using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.AccesoDatos.Repositorios;

public class UsuarioRepositorio : RepositorioBase<Usuario>, IUsuarioRepositorio
{
    public UsuarioRepositorio(EcommerceDbContext contexto) : base(contexto)
    {
    }

    public async Task<Usuario?> ObtenerPorCorreoAsync(string correo)
        => await DbSet.Include(u => u.Cliente).FirstOrDefaultAsync(u => u.Correo == correo);
}
