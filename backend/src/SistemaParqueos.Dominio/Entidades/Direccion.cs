namespace SistemaParqueos.Dominio.Entidades;

public class Direccion : EntidadAuditable
{
    public int DireccionId { get; set; }
    public int ClienteId { get; set; }
    public string Etiqueta { get; set; } = string.Empty;
    public string Linea1 { get; set; } = string.Empty;
    public string? Linea2 { get; set; }
    public string Ciudad { get; set; } = string.Empty;
    public string Provincia { get; set; } = string.Empty;
    public string CodigoPostal { get; set; } = string.Empty;
    public string Pais { get; set; } = string.Empty;
    public bool EsPredeterminada { get; set; }
    public bool Activo { get; set; } = true;

    public Cliente Cliente { get; set; } = null!;
    public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
