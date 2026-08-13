using SistemaParqueos.AccesoDatos.Interfaces;
using SistemaParqueos.Dominio.DTOs.Pedido;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.LogicaNegocio.Interfaces;
using SistemaParqueos.Utilitarios.Excepciones;

namespace SistemaParqueos.LogicaNegocio.Servicios;

public class PedidoServicio : IPedidoServicio
{
    private const decimal PorcentajeImpuesto = 0.13m;

    private readonly IPedidoRepositorio _pedidoRepositorio;
    private readonly ICarritoRepositorio _carritoRepositorio;
    private readonly ICarritoItemRepositorio _carritoItemRepositorio;
    private readonly IDireccionRepositorio _direccionRepositorio;
    private readonly IDetallePedidoRepositorio _detalleRepositorio;

    public PedidoServicio(
        IPedidoRepositorio pedidoRepositorio,
        ICarritoRepositorio carritoRepositorio,
        ICarritoItemRepositorio carritoItemRepositorio,
        IDireccionRepositorio direccionRepositorio,
        IDetallePedidoRepositorio detalleRepositorio)
    {
        _pedidoRepositorio = pedidoRepositorio;
        _carritoRepositorio = carritoRepositorio;
        _carritoItemRepositorio = carritoItemRepositorio;
        _direccionRepositorio = direccionRepositorio;
        _detalleRepositorio = detalleRepositorio;
    }

    public async Task<List<PedidoDto>> ListarPorClienteAsync(int clienteId)
        => (await _pedidoRepositorio.ListarPorClienteAsync(clienteId)).Select(MapearDto).ToList();

    public async Task<List<PedidoDto>> ListarTodosAsync()
        => (await _pedidoRepositorio.ListarAsync()).Select(MapearDto).ToList();

    public async Task<PedidoDto> ObtenerPropioAsync(int clienteId, int pedidoId)
    {
        var pedido = await _pedidoRepositorio.ObtenerConDetalleAsync(pedidoId)
            ?? throw new NoEncontradoException($"No se encontró el pedido con Id {pedidoId}.");

        if (pedido.ClienteId != clienteId)
            throw new NoEncontradoException($"No se encontró el pedido con Id {pedidoId}.");

        return MapearDto(pedido);
    }

    public async Task<PedidoDto> ObtenerAdminAsync(int pedidoId)
    {
        var pedido = await _pedidoRepositorio.ObtenerConDetalleAsync(pedidoId)
            ?? throw new NoEncontradoException($"No se encontró el pedido con Id {pedidoId}.");
        return MapearDto(pedido);
    }

    public async Task<PedidoDto> CrearDesdeCarritoAsync(int clienteId, PedidoCrearDto dto)
    {
        var direccion = await _direccionRepositorio.ObtenerPorIdAsync(dto.DireccionId)
            ?? throw new NoEncontradoException($"No se encontró la dirección con Id {dto.DireccionId}.");

        if (direccion.ClienteId != clienteId)
            throw new ReglaNegocioException("La dirección indicada no pertenece al cliente.");

        var carrito = await _carritoRepositorio.ObtenerPorClienteAsync(clienteId)
            ?? throw new NoEncontradoException("No se encontró el carrito del cliente.");

        if (!carrito.Items.Any())
            throw new ReglaNegocioException("El carrito está vacío.");

        foreach (var item in carrito.Items)
        {
            if (item.Cantidad > item.Producto.Stock)
                throw new ReglaNegocioException($"No hay suficiente stock de {item.Producto.Nombre}.");
        }

        var subtotal = carrito.Items.Sum(i => i.Cantidad * i.Producto.Precio);
        var impuesto = Math.Round(subtotal * PorcentajeImpuesto, 2);

        var pedido = new Pedido
        {
            ClienteId = clienteId,
            DireccionId = dto.DireccionId,
            FechaPedido = DateTime.UtcNow,
            Estado = EstadoPedido.Pendiente,
            Subtotal = subtotal,
            Impuesto = impuesto,
            Total = subtotal + impuesto,
            CreadoEn = DateTime.UtcNow
        };
        await _pedidoRepositorio.InsertarAsync(pedido);

        foreach (var item in carrito.Items)
        {
            await _detalleRepositorio.InsertarAsync(new DetallePedido
            {
                PedidoId = pedido.PedidoId,
                ProductoId = item.ProductoId,
                Cantidad = item.Cantidad,
                PrecioUnitario = item.Producto.Precio,
                Subtotal = item.Cantidad * item.Producto.Precio,
                CreadoEn = DateTime.UtcNow
            });
        }

        foreach (var item in carrito.Items.ToList())
            await _carritoItemRepositorio.EliminarFisicoAsync(item);

        return await ObtenerPropioAsync(clienteId, pedido.PedidoId);
    }

    public async Task<PedidoDto> CambiarEstadoAsync(int pedidoId, PedidoActualizarEstadoDto dto)
    {
        var pedido = await _pedidoRepositorio.ObtenerConDetalleAsync(pedidoId)
            ?? throw new NoEncontradoException($"No se encontró el pedido con Id {pedidoId}.");

        pedido.Estado = dto.Estado;
        pedido.ActualizadoEn = DateTime.UtcNow;
        await _pedidoRepositorio.ModificarAsync(pedido);

        return MapearDto(pedido);
    }

    private static PedidoDto MapearDto(Pedido p) => new()
    {
        PedidoId = p.PedidoId,
        ClienteId = p.ClienteId,
        ClienteNombre = p.Cliente is null ? string.Empty : $"{p.Cliente.Nombre} {p.Cliente.Apellidos}",
        DireccionId = p.DireccionId,
        DireccionTexto = p.Direccion is null ? string.Empty : $"{p.Direccion.Linea1}, {p.Direccion.Ciudad}, {p.Direccion.Provincia}",
        FechaPedido = p.FechaPedido,
        Estado = p.Estado,
        Subtotal = p.Subtotal,
        Impuesto = p.Impuesto,
        Total = p.Total,
        Detalles = p.Detalles.Select(d => new DetallePedidoDto
        {
            DetallePedidoId = d.DetallePedidoId,
            ProductoId = d.ProductoId,
            ProductoNombre = d.Producto?.Nombre ?? string.Empty,
            Cantidad = d.Cantidad,
            PrecioUnitario = d.PrecioUnitario,
            Subtotal = d.Subtotal
        }).ToList()
    };
}
