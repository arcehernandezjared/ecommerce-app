using SistemaParqueos.AccesoDatos.Interfaces;
using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.AccesoDatos.Repositorios;

public class DetallePedidoRepositorio : RepositorioBase<DetallePedido>, IDetallePedidoRepositorio
{
    public DetallePedidoRepositorio(EcommerceDbContext contexto) : base(contexto)
    {
    }
}
