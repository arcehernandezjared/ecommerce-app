namespace SistemaParqueos.Dominio.DTOs.Auth;

public class AuthRespuestaDto
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiraEn { get; set; }
    public int UsuarioId { get; set; }
    public string Correo { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public int? ClienteId { get; set; }
    public string Nombre { get; set; } = string.Empty;
}
