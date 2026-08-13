using SistemaParqueos.Dominio.DTOs.Categoria;

namespace SistemaParqueos.LogicaNegocio.Interfaces;

public interface ICategoriaServicio
{
    Task<List<CategoriaDto>> ListarAsync(bool soloActivas);
    Task<CategoriaDto> ObtenerPorIdAsync(int id);
    Task<CategoriaDto> InsertarAsync(CategoriaCrearDto dto);
    Task<CategoriaDto> ModificarAsync(int id, CategoriaActualizarDto dto);
    Task EliminarAsync(int id);
}
