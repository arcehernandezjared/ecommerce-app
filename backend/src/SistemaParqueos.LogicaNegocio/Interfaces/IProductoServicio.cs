using SistemaParqueos.Dominio.DTOs.Producto;

namespace SistemaParqueos.LogicaNegocio.Interfaces;

public interface IProductoServicio
{
    Task<List<ProductoDto>> ListarAsync(bool soloActivos);
    Task<List<ProductoDto>> BuscarAsync(string? texto, int? categoriaId);
    Task<ProductoDto> ObtenerPorIdAsync(int id);
    Task<ProductoDto> InsertarAsync(ProductoCrearDto dto);
    Task<ProductoDto> ModificarAsync(int id, ProductoActualizarDto dto);
    Task EliminarAsync(int id);
}
