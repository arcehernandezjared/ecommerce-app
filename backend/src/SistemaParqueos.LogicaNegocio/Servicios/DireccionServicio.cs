using SistemaParqueos.AccesoDatos.Interfaces;
using SistemaParqueos.Dominio.DTOs.Direccion;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.LogicaNegocio.Interfaces;
using SistemaParqueos.Utilitarios.Excepciones;

namespace SistemaParqueos.LogicaNegocio.Servicios;

public class DireccionServicio : IDireccionServicio
{
    private readonly IDireccionRepositorio _repositorio;

    public DireccionServicio(IDireccionRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<List<DireccionDto>> ListarPorClienteAsync(int clienteId)
        => (await _repositorio.ListarPorClienteAsync(clienteId)).Select(MapearDto).ToList();

    public async Task<DireccionDto> ObtenerPorIdAsync(int clienteId, int id)
        => MapearDto(await ObtenerPropiaAsync(clienteId, id));

    public async Task<DireccionDto> InsertarAsync(int clienteId, DireccionCrearDto dto)
    {
        if (dto.EsPredeterminada)
            await QuitarPredeterminadaActualAsync(clienteId);

        var entidad = new Direccion
        {
            ClienteId = clienteId,
            Etiqueta = dto.Etiqueta,
            Linea1 = dto.Linea1,
            Linea2 = dto.Linea2,
            Ciudad = dto.Ciudad,
            Provincia = dto.Provincia,
            CodigoPostal = dto.CodigoPostal,
            Pais = dto.Pais,
            EsPredeterminada = dto.EsPredeterminada,
            CreadoEn = DateTime.UtcNow
        };
        await _repositorio.InsertarAsync(entidad);
        return MapearDto(entidad);
    }

    public async Task<DireccionDto> ModificarAsync(int clienteId, int id, DireccionActualizarDto dto)
    {
        var entidad = await ObtenerPropiaAsync(clienteId, id);

        if (dto.EsPredeterminada && !entidad.EsPredeterminada)
            await QuitarPredeterminadaActualAsync(clienteId);

        entidad.Etiqueta = dto.Etiqueta;
        entidad.Linea1 = dto.Linea1;
        entidad.Linea2 = dto.Linea2;
        entidad.Ciudad = dto.Ciudad;
        entidad.Provincia = dto.Provincia;
        entidad.CodigoPostal = dto.CodigoPostal;
        entidad.Pais = dto.Pais;
        entidad.EsPredeterminada = dto.EsPredeterminada;
        entidad.Activo = dto.Activo;
        entidad.ActualizadoEn = DateTime.UtcNow;

        await _repositorio.ModificarAsync(entidad);
        return MapearDto(entidad);
    }

    public async Task EliminarAsync(int clienteId, int id)
    {
        var entidad = await ObtenerPropiaAsync(clienteId, id);
        await _repositorio.EliminarFisicoAsync(entidad);
    }

    private async Task<Direccion> ObtenerPropiaAsync(int clienteId, int id)
    {
        var entidad = await _repositorio.ObtenerPorIdAsync(id)
            ?? throw new NoEncontradoException($"No se encontró la dirección con Id {id}.");

        if (entidad.ClienteId != clienteId)
            throw new NoEncontradoException($"No se encontró la dirección con Id {id}.");

        return entidad;
    }

    private async Task QuitarPredeterminadaActualAsync(int clienteId)
    {
        var actual = (await _repositorio.ListarPorClienteAsync(clienteId)).FirstOrDefault(x => x.EsPredeterminada);
        if (actual is null) return;

        actual.EsPredeterminada = false;
        actual.ActualizadoEn = DateTime.UtcNow;
        await _repositorio.ModificarAsync(actual);
    }

    private static DireccionDto MapearDto(Direccion d) => new()
    {
        DireccionId = d.DireccionId,
        ClienteId = d.ClienteId,
        Etiqueta = d.Etiqueta,
        Linea1 = d.Linea1,
        Linea2 = d.Linea2,
        Ciudad = d.Ciudad,
        Provincia = d.Provincia,
        CodigoPostal = d.CodigoPostal,
        Pais = d.Pais,
        EsPredeterminada = d.EsPredeterminada,
        Activo = d.Activo
    };
}
