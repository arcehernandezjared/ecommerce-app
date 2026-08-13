using SistemaParqueos.AccesoDatos.Interfaces;
using SistemaParqueos.Dominio.DTOs.Auth;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.LogicaNegocio.Interfaces;
using SistemaParqueos.Utilitarios.Excepciones;
using SistemaParqueos.Utilitarios.Seguridad;

namespace SistemaParqueos.LogicaNegocio.Servicios;

public class AuthServicio : IAuthServicio
{
    private readonly IUsuarioRepositorio _usuarioRepositorio;
    private readonly IClienteRepositorio _clienteRepositorio;
    private readonly ICarritoRepositorio _carritoRepositorio;
    private readonly IGeneradorToken _generadorToken;

    public AuthServicio(
        IUsuarioRepositorio usuarioRepositorio,
        IClienteRepositorio clienteRepositorio,
        ICarritoRepositorio carritoRepositorio,
        IGeneradorToken generadorToken)
    {
        _usuarioRepositorio = usuarioRepositorio;
        _clienteRepositorio = clienteRepositorio;
        _carritoRepositorio = carritoRepositorio;
        _generadorToken = generadorToken;
    }

    public async Task<AuthRespuestaDto> RegistrarAsync(RegistroDto dto)
    {
        if (await _usuarioRepositorio.ExisteAsync(x => x.Correo == dto.Correo))
            throw new ReglaNegocioException("Ya existe una cuenta registrada con ese correo.");

        var cliente = new Cliente
        {
            Nombre = dto.Nombre,
            Apellidos = dto.Apellidos,
            Correo = dto.Correo,
            Telefono = dto.Telefono,
            CreadoEn = DateTime.UtcNow
        };
        await _clienteRepositorio.InsertarAsync(cliente);

        await _carritoRepositorio.InsertarAsync(new Carrito
        {
            ClienteId = cliente.ClienteId,
            CreadoEn = DateTime.UtcNow
        });

        var usuario = new Usuario
        {
            Correo = dto.Correo,
            PasswordHash = PasswordHasher.Hash(dto.Password),
            Rol = RolUsuario.Cliente,
            ClienteId = cliente.ClienteId,
            CreadoEn = DateTime.UtcNow
        };
        await _usuarioRepositorio.InsertarAsync(usuario);

        return GenerarRespuesta(usuario, $"{cliente.Nombre} {cliente.Apellidos}");
    }

    public async Task<AuthRespuestaDto> LoginAsync(LoginDto dto)
    {
        var usuario = await _usuarioRepositorio.ObtenerPorCorreoAsync(dto.Correo)
            ?? throw new ReglaNegocioException("Correo o contraseña incorrectos.");

        if (!usuario.Activo)
            throw new ReglaNegocioException("La cuenta está inactiva.");

        if (!PasswordHasher.Verificar(dto.Password, usuario.PasswordHash))
            throw new ReglaNegocioException("Correo o contraseña incorrectos.");

        var nombre = usuario.Rol == RolUsuario.Admin
            ? "Administrador"
            : $"{usuario.Cliente?.Nombre} {usuario.Cliente?.Apellidos}".Trim();

        return GenerarRespuesta(usuario, nombre);
    }

    private AuthRespuestaDto GenerarRespuesta(Usuario usuario, string nombre)
    {
        var (token, expiraEn) = _generadorToken.Generar(usuario.UsuarioId, usuario.Correo, usuario.Rol, usuario.ClienteId, nombre);

        return new AuthRespuestaDto
        {
            Token = token,
            ExpiraEn = expiraEn,
            UsuarioId = usuario.UsuarioId,
            Correo = usuario.Correo,
            Rol = usuario.Rol,
            ClienteId = usuario.ClienteId,
            Nombre = nombre
        };
    }
}
