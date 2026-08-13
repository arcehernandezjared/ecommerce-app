namespace SistemaParqueos.Dominio.DTOs.Direccion;

public class DireccionActualizarDto
{
    public string Etiqueta { get; set; } = string.Empty;
    public string Linea1 { get; set; } = string.Empty;
    public string? Linea2 { get; set; }
    public string Ciudad { get; set; } = string.Empty;
    public string Provincia { get; set; } = string.Empty;
    public string CodigoPostal { get; set; } = string.Empty;
    public string Pais { get; set; } = string.Empty;
    public bool EsPredeterminada { get; set; }
    public bool Activo { get; set; } = true;
}
