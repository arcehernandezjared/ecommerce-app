using SistemaParqueos.AccesoDatos.Interfaces;
using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.AccesoDatos.Repositorios;

public class CategoriaRepositorio : RepositorioBase<Categoria>, ICategoriaRepositorio
{
    public CategoriaRepositorio(EcommerceDbContext contexto) : base(contexto)
    {
    }
}
