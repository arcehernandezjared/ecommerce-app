namespace SistemaParqueos.Dominio.Entidades;

public static class RolUsuario
{
    public const string Admin = "Admin";
    public const string Cliente = "Cliente";
}

public class Usuario : EntidadAuditable
{
    public int UsuarioId { get; set; }
    public string Correo { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Rol { get; set; } = RolUsuario.Cliente;
    public bool Activo { get; set; } = true;

    public int? ClienteId { get; set; }
    public Cliente? Cliente { get; set; }
}
