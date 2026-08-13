namespace SistemaParqueos.Dominio.DTOs.Categoria;

public class CategoriaActualizarDto
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool Activo { get; set; } = true;
}
