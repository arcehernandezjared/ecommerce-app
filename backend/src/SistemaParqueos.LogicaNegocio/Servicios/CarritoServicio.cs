using SistemaParqueos.AccesoDatos.Interfaces;
using SistemaParqueos.Dominio.DTOs.Carrito;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.LogicaNegocio.Interfaces;
using SistemaParqueos.Utilitarios.Excepciones;

namespace SistemaParqueos.LogicaNegocio.Servicios;

public class CarritoServicio : ICarritoServicio
{
    private readonly ICarritoRepositorio _carritoRepositorio;
    private readonly ICarritoItemRepositorio _itemRepositorio;
    private readonly IProductoRepositorio _productoRepositorio;

    public CarritoServicio(
        ICarritoRepositorio carritoRepositorio,
        ICarritoItemRepositorio itemRepositorio,
        IProductoRepositorio productoRepositorio)
    {
        _carritoRepositorio = carritoRepositorio;
        _itemRepositorio = itemRepositorio;
        _productoRepositorio = productoRepositorio;
    }

    public async Task<CarritoDto> ObtenerAsync(int clienteId)
        => MapearDto(await ObtenerCarritoDelClienteAsync(clienteId));

    public async Task<CarritoDto> AgregarItemAsync(int clienteId, CarritoAgregarItemDto dto)
    {
        var producto = await _productoRepositorio.ObtenerPorIdAsync(dto.ProductoId)
            ?? throw new NoEncontradoException($"No se encontró el producto con Id {dto.ProductoId}.");

        if (!producto.Activo)
            throw new ReglaNegocioException("El producto no está disponible.");

        var carrito = await ObtenerCarritoDelClienteAsync(clienteId);
        var item = await _itemRepositorio.ObtenerPorCarritoYProductoAsync(carrito.CarritoId, dto.ProductoId);
        var cantidadFinal = (item?.Cantidad ?? 0) + dto.Cantidad;

        if (cantidadFinal > producto.Stock)
            throw new ReglaNegocioException($"Solo hay {producto.Stock} unidades disponibles de {producto.Nombre}.");

        if (item is null)
        {
            await _itemRepositorio.InsertarAsync(new CarritoItem
            {
                CarritoId = carrito.CarritoId,
                ProductoId = dto.ProductoId,
                Cantidad = dto.Cantidad,
                CreadoEn = DateTime.UtcNow
            });
        }
        else
        {
            item.Cantidad = cantidadFinal;
            item.ActualizadoEn = DateTime.UtcNow;
            await _itemRepositorio.ModificarAsync(item);
        }

        return await ObtenerAsync(clienteId);
    }

    public async Task<CarritoDto> ActualizarItemAsync(int clienteId, int carritoItemId, CarritoActualizarItemDto dto)
    {
        var carrito = await ObtenerCarritoDelClienteAsync(clienteId);
        var item = ObtenerItemPropio(carrito, carritoItemId);

        var producto = await _productoRepositorio.ObtenerPorIdAsync(item.ProductoId)
            ?? throw new NoEncontradoException($"No se encontró el producto con Id {item.ProductoId}.");

        if (dto.Cantidad > producto.Stock)
            throw new ReglaNegocioException($"Solo hay {producto.Stock} unidades disponibles de {producto.Nombre}.");

        item.Cantidad = dto.Cantidad;
        item.ActualizadoEn = DateTime.UtcNow;
        await _itemRepositorio.ModificarAsync(item);

        return await ObtenerAsync(clienteId);
    }

    public async Task<CarritoDto> EliminarItemAsync(int clienteId, int carritoItemId)
    {
        var carrito = await ObtenerCarritoDelClienteAsync(clienteId);
        var item = ObtenerItemPropio(carrito, carritoItemId);

        await _itemRepositorio.EliminarFisicoAsync(item);
        return await ObtenerAsync(clienteId);
    }

    public async Task<CarritoDto> VaciarAsync(int clienteId)
    {
        var carrito = await ObtenerCarritoDelClienteAsync(clienteId);
        foreach (var item in carrito.Items.ToList())
            await _itemRepositorio.EliminarFisicoAsync(item);

        return await ObtenerAsync(clienteId);
    }

    private async Task<Carrito> ObtenerCarritoDelClienteAsync(int clienteId)
        => await _carritoRepositorio.ObtenerPorClienteAsync(clienteId)
            ?? throw new NoEncontradoException("No se encontró el carrito del cliente.");

    private static CarritoItem ObtenerItemPropio(Carrito carrito, int carritoItemId)
        => carrito.Items.FirstOrDefault(x => x.CarritoItemId == carritoItemId)
            ?? throw new NoEncontradoException($"No se encontró el ítem con Id {carritoItemId} en el carrito.");

    private static CarritoDto MapearDto(Carrito carrito) => new()
    {
        CarritoId = carrito.CarritoId,
        ClienteId = carrito.ClienteId,
        Items = carrito.Items.Select(i => new CarritoItemDto
        {
            CarritoItemId = i.CarritoItemId,
            ProductoId = i.ProductoId,
            ProductoNombre = i.Producto.Nombre,
            ProductoImagenUrl = i.Producto.ImagenUrl,
            PrecioUnitario = i.Producto.Precio,
            Cantidad = i.Cantidad,
            StockDisponible = i.Producto.Stock,
            Subtotal = i.Producto.Precio * i.Cantidad
        }).ToList(),
        Total = carrito.Items.Sum(i => i.Producto.Precio * i.Cantidad)
    };
}
