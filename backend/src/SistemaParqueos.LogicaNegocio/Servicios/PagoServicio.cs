using SistemaParqueos.AccesoDatos.Interfaces;
using SistemaParqueos.Dominio.DTOs.Pago;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.LogicaNegocio.Interfaces;
using SistemaParqueos.Utilitarios.Excepciones;

namespace SistemaParqueos.LogicaNegocio.Servicios;

// Procesador de pago simulado: no se integra con una pasarela real, siempre aprueba
// pagos sobre pedidos pendientes válidos (uso académico/demo).
public class PagoServicio : IPagoServicio
{
    private readonly IPagoRepositorio _pagoRepositorio;
    private readonly IPedidoRepositorio _pedidoRepositorio;
    private readonly IFacturaRepositorio _facturaRepositorio;
    private readonly IProductoRepositorio _productoRepositorio;

    public PagoServicio(
        IPagoRepositorio pagoRepositorio,
        IPedidoRepositorio pedidoRepositorio,
        IFacturaRepositorio facturaRepositorio,
        IProductoRepositorio productoRepositorio)
    {
        _pagoRepositorio = pagoRepositorio;
        _pedidoRepositorio = pedidoRepositorio;
        _facturaRepositorio = facturaRepositorio;
        _productoRepositorio = productoRepositorio;
    }

    public async Task<PagoDto> ProcesarPagoAsync(int clienteId, PagoCrearDto dto)
    {
        var pedido = await _pedidoRepositorio.ObtenerConDetalleAsync(dto.PedidoId)
            ?? throw new NoEncontradoException($"No se encontró el pedido con Id {dto.PedidoId}.");

        if (pedido.ClienteId != clienteId)
            throw new NoEncontradoException($"No se encontró el pedido con Id {dto.PedidoId}.");

        if (pedido.Estado != EstadoPedido.Pendiente)
            throw new ReglaNegocioException("El pedido no está pendiente de pago.");

        foreach (var detalle in pedido.Detalles)
        {
            var producto = await _productoRepositorio.ObtenerPorIdAsync(detalle.ProductoId)
                ?? throw new NoEncontradoException($"No se encontró el producto con Id {detalle.ProductoId}.");

            if (detalle.Cantidad > producto.Stock)
                throw new ReglaNegocioException($"No hay suficiente stock de {producto.Nombre} para completar el pago.");

            producto.Stock -= detalle.Cantidad;
            producto.ActualizadoEn = DateTime.UtcNow;
            await _productoRepositorio.ModificarAsync(producto);
        }

        var pago = new Pago
        {
            PedidoId = pedido.PedidoId,
            MetodoPago = dto.MetodoPago,
            MontoPagado = pedido.Total,
            Estado = EstadoPago.Aprobado,
            ReferenciaTransaccion = Guid.NewGuid().ToString("N")[..12].ToUpperInvariant(),
            FechaPago = DateTime.UtcNow,
            CreadoEn = DateTime.UtcNow
        };
        await _pagoRepositorio.InsertarAsync(pago);

        pedido.Estado = EstadoPedido.Pagado;
        pedido.ActualizadoEn = DateTime.UtcNow;
        await _pedidoRepositorio.ModificarAsync(pedido);

        await _facturaRepositorio.InsertarAsync(new Factura
        {
            PedidoId = pedido.PedidoId,
            FechaFactura = DateTime.UtcNow,
            MontoTotal = pedido.Total,
            CreadoEn = DateTime.UtcNow
        });

        return MapearDto(pago);
    }

    public async Task<List<PagoDto>> ListarPorPedidoAsync(int pedidoId)
        => (await _pagoRepositorio.ListarPorPedidoAsync(pedidoId)).Select(MapearDto).ToList();

    private static PagoDto MapearDto(Pago p) => new()
    {
        PagoId = p.PagoId,
        PedidoId = p.PedidoId,
        MetodoPago = p.MetodoPago,
        MontoPagado = p.MontoPagado,
        Estado = p.Estado,
        ReferenciaTransaccion = p.ReferenciaTransaccion,
        FechaPago = p.FechaPago
    };
}
