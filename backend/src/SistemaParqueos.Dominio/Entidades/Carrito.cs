namespace SistemaParqueos.Dominio.Entidades;

public class Carrito : EntidadAuditable
{
    public int CarritoId { get; set; }
    public int ClienteId { get; set; }

    public Cliente Cliente { get; set; } = null!;
    public ICollection<CarritoItem> Items { get; set; } = new List<CarritoItem>();
}
