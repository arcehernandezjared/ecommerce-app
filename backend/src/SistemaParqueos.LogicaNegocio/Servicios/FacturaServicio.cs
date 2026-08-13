using SistemaParqueos.AccesoDatos.Interfaces;
using SistemaParqueos.Dominio.DTOs.Factura;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.LogicaNegocio.Interfaces;
using SistemaParqueos.Utilitarios.Excepciones;

namespace SistemaParqueos.LogicaNegocio.Servicios;

public class FacturaServicio : IFacturaServicio
{
    private readonly IFacturaRepositorio _facturaRepositorio;
    private readonly IPedidoRepositorio _pedidoRepositorio;

    public FacturaServicio(IFacturaRepositorio facturaRepositorio, IPedidoRepositorio pedidoRepositorio)
    {
        _facturaRepositorio = facturaRepositorio;
        _pedidoRepositorio = pedidoRepositorio;
    }

    public async Task<FacturaDto> ObtenerPorPedidoAsync(int clienteId, int pedidoId)
    {
        var pedido = await _pedidoRepositorio.ObtenerPorIdAsync(pedidoId)
            ?? throw new NoEncontradoException($"No se encontró el pedido con Id {pedidoId}.");

        if (pedido.ClienteId != clienteId)
            throw new NoEncontradoException($"No se encontró el pedido con Id {pedidoId}.");

        return await ObtenerFacturaAsync(pedidoId);
    }

    public async Task<FacturaDto> ObtenerPorPedidoAdminAsync(int pedidoId)
        => await ObtenerFacturaAsync(pedidoId);

    private async Task<FacturaDto> ObtenerFacturaAsync(int pedidoId)
    {
        var factura = await _facturaRepositorio.ObtenerPorPedidoAsync(pedidoId)
            ?? throw new NoEncontradoException("Este pedido aún no tiene factura generada.");
        return MapearDto(factura);
    }

    private static FacturaDto MapearDto(Factura f) => new()
    {
        FacturaId = f.FacturaId,
        PedidoId = f.PedidoId,
        FechaFactura = f.FechaFactura,
        MontoTotal = f.MontoTotal
    };
}
