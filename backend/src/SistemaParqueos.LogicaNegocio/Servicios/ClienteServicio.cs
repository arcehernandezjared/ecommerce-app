using SistemaParqueos.AccesoDatos.Interfaces;
using SistemaParqueos.Dominio.DTOs.Cliente;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.LogicaNegocio.Interfaces;
using SistemaParqueos.Utilitarios.Excepciones;

namespace SistemaParqueos.LogicaNegocio.Servicios;

public class ClienteServicio : IClienteServicio
{
    private readonly IClienteRepositorio _repositorio;

    public ClienteServicio(IClienteRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<List<ClienteDto>> ListarAsync()
        => (await _repositorio.ListarAsync()).Select(MapearDto).ToList();

    public async Task<ClienteDto> ObtenerPorIdAsync(int id)
    {
        var entidad = await _repositorio.ObtenerPorIdAsync(id)
            ?? throw new NoEncontradoException($"No se encontró el cliente con Id {id}.");
        return MapearDto(entidad);
    }

    public async Task<List<ClienteDto>> BuscarAsync(string texto)
        => (await _repositorio.BuscarAsync(texto)).Select(MapearDto).ToList();

    public async Task<ClienteDto> ModificarAsync(int id, ClienteActualizarDto dto)
    {
        var entidad = await _repositorio.ObtenerPorIdAsync(id)
            ?? throw new NoEncontradoException($"No se encontró el cliente con Id {id}.");

        if (await _repositorio.ExisteAsync(x => x.Correo == dto.Correo && x.ClienteId != id))
            throw new ReglaNegocioException("Ya existe un cliente registrado con ese correo.");

        entidad.Nombre = dto.Nombre;
        entidad.Apellidos = dto.Apellidos;
        entidad.Correo = dto.Correo;
        entidad.Telefono = dto.Telefono;
        entidad.Activo = dto.Activo;
        entidad.ActualizadoEn = DateTime.UtcNow;

        await _repositorio.ModificarAsync(entidad);
        return MapearDto(entidad);
    }

    private static ClienteDto MapearDto(Cliente c) => new()
    {
        ClienteId = c.ClienteId,
        Nombre = c.Nombre,
        Apellidos = c.Apellidos,
        Correo = c.Correo,
        Telefono = c.Telefono,
        Activo = c.Activo
    };
}
