namespace SistemaParqueos.Dominio.Entidades;

public class Producto : EntidadAuditable
{
    public int ProductoId { get; set; }
    public int CategoriaId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public string Sku { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public string? ImagenUrl { get; set; }
    public string? Color { get; set; }
    public bool Activo { get; set; } = true;

    public Categoria Categoria { get; set; } = null!;
    public ICollection<CarritoItem> CarritoItems { get; set; } = new List<CarritoItem>();
    public ICollection<DetallePedido> DetallesPedido { get; set; } = new List<DetallePedido>();
}
