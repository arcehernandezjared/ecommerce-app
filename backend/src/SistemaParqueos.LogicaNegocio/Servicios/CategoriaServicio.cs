using SistemaParqueos.AccesoDatos.Interfaces;
using SistemaParqueos.Dominio.DTOs.Categoria;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.LogicaNegocio.Interfaces;
using SistemaParqueos.Utilitarios.Excepciones;

namespace SistemaParqueos.LogicaNegocio.Servicios;

public class CategoriaServicio : ICategoriaServicio
{
    private readonly ICategoriaRepositorio _repositorio;

    public CategoriaServicio(ICategoriaRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<List<CategoriaDto>> ListarAsync(bool soloActivas)
    {
        var datos = await _repositorio.ListarAsync();
        if (soloActivas) datos = datos.Where(x => x.Activo).ToList();
        return datos.Select(MapearDto).ToList();
    }

    public async Task<CategoriaDto> ObtenerPorIdAsync(int id)
    {
        var entidad = await _repositorio.ObtenerPorIdAsync(id)
            ?? throw new NoEncontradoException($"No se encontró la categoría con Id {id}.");
        return MapearDto(entidad);
    }

    public async Task<CategoriaDto> InsertarAsync(CategoriaCrearDto dto)
    {
        if (await _repositorio.ExisteAsync(x => x.Nombre == dto.Nombre))
            throw new ReglaNegocioException("Ya existe una categoría con ese nombre.");

        var entidad = new Categoria
        {
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion,
            CreadoEn = DateTime.UtcNow
        };
        await _repositorio.InsertarAsync(entidad);
        return MapearDto(entidad);
    }

    public async Task<CategoriaDto> ModificarAsync(int id, CategoriaActualizarDto dto)
    {
        var entidad = await _repositorio.ObtenerPorIdAsync(id)
            ?? throw new NoEncontradoException($"No se encontró la categoría con Id {id}.");

        if (await _repositorio.ExisteAsync(x => x.Nombre == dto.Nombre && x.CategoriaId != id))
            throw new ReglaNegocioException("Ya existe una categoría con ese nombre.");

        entidad.Nombre = dto.Nombre;
        entidad.Descripcion = dto.Descripcion;
        entidad.Activo = dto.Activo;
        entidad.ActualizadoEn = DateTime.UtcNow;

        await _repositorio.ModificarAsync(entidad);
        return MapearDto(entidad);
    }

    public async Task EliminarAsync(int id)
    {
        var entidad = await _repositorio.ObtenerPorIdAsync(id)
            ?? throw new NoEncontradoException($"No se encontró la categoría con Id {id}.");

        await _repositorio.EliminarFisicoAsync(entidad);
    }

    private static CategoriaDto MapearDto(Categoria c) => new()
    {
        CategoriaId = c.CategoriaId,
        Nombre = c.Nombre,
        Descripcion = c.Descripcion,
        Activo = c.Activo
    };
}
