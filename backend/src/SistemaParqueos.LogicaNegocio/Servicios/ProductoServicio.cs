using SistemaParqueos.AccesoDatos.Interfaces;
using SistemaParqueos.Dominio.DTOs.Producto;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.LogicaNegocio.Interfaces;
using SistemaParqueos.Utilitarios.Excepciones;

namespace SistemaParqueos.LogicaNegocio.Servicios;

public class ProductoServicio : IProductoServicio
{
    private readonly IProductoRepositorio _repositorio;
    private readonly ICategoriaRepositorio _categoriaRepositorio;

    public ProductoServicio(IProductoRepositorio repositorio, ICategoriaRepositorio categoriaRepositorio)
    {
        _repositorio = repositorio;
        _categoriaRepositorio = categoriaRepositorio;
    }

    public async Task<List<ProductoDto>> ListarAsync(bool soloActivos)
    {
        var datos = await _repositorio.ListarAsync();
        if (soloActivos) datos = datos.Where(x => x.Activo).ToList();
        return datos.Select(MapearDto).ToList();
    }

    public async Task<List<ProductoDto>> BuscarAsync(string? texto, int? categoriaId)
        => (await _repositorio.BuscarAsync(texto, categoriaId))
            .Where(x => x.Activo)
            .Select(MapearDto)
            .ToList();

    public async Task<ProductoDto> ObtenerPorIdAsync(int id)
    {
        var entidad = await _repositorio.ObtenerPorIdAsync(id)
            ?? throw new NoEncontradoException($"No se encontró el producto con Id {id}.");
        return MapearDto(entidad);
    }

    public async Task<ProductoDto> InsertarAsync(ProductoCrearDto dto)
    {
        await ValidarCategoriaAsync(dto.CategoriaId);

        if (await _repositorio.ExisteAsync(x => x.Sku == dto.Sku))
            throw new ReglaNegocioException("Ya existe un producto con ese SKU.");

        var entidad = new Producto
        {
            CategoriaId = dto.CategoriaId,
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion,
            Sku = dto.Sku,
            Precio = dto.Precio,
            Stock = dto.Stock,
            ImagenUrl = dto.ImagenUrl,
            Color = dto.Color,
            CreadoEn = DateTime.UtcNow
        };
        await _repositorio.InsertarAsync(entidad);
        return await ObtenerPorIdAsync(entidad.ProductoId);
    }

    public async Task<ProductoDto> ModificarAsync(int id, ProductoActualizarDto dto)
    {
        var entidad = await _repositorio.ObtenerPorIdAsync(id)
            ?? throw new NoEncontradoException($"No se encontró el producto con Id {id}.");

        await ValidarCategoriaAsync(dto.CategoriaId);

        if (await _repositorio.ExisteAsync(x => x.Sku == dto.Sku && x.ProductoId != id))
            throw new ReglaNegocioException("Ya existe un producto con ese SKU.");

        entidad.CategoriaId = dto.CategoriaId;
        entidad.Nombre = dto.Nombre;
        entidad.Descripcion = dto.Descripcion;
        entidad.Sku = dto.Sku;
        entidad.Precio = dto.Precio;
        entidad.Stock = dto.Stock;
        entidad.ImagenUrl = dto.ImagenUrl;
        entidad.Color = dto.Color;
        entidad.Activo = dto.Activo;
        entidad.ActualizadoEn = DateTime.UtcNow;

        await _repositorio.ModificarAsync(entidad);
        return await ObtenerPorIdAsync(id);
    }

    public async Task EliminarAsync(int id)
    {
        var entidad = await _repositorio.ObtenerPorIdAsync(id)
            ?? throw new NoEncontradoException($"No se encontró el producto con Id {id}.");

        await _repositorio.EliminarFisicoAsync(entidad);
    }

    private async Task ValidarCategoriaAsync(int categoriaId)
    {
        if (!await _categoriaRepositorio.ExisteAsync(x => x.CategoriaId == categoriaId))
            throw new ReglaNegocioException("La categoría indicada no existe.");
    }

    private static ProductoDto MapearDto(Producto p) => new()
    {
        ProductoId = p.ProductoId,
        CategoriaId = p.CategoriaId,
        CategoriaNombre = p.Categoria?.Nombre ?? string.Empty,
        Nombre = p.Nombre,
        Descripcion = p.Descripcion,
        Sku = p.Sku,
        Precio = p.Precio,
        Stock = p.Stock,
        ImagenUrl = p.ImagenUrl,
        Color = p.Color,
        Activo = p.Activo
    };
}
