namespace SistemaParqueos.Dominio.Entidades;

public class CarritoItem : EntidadAuditable
{
    public int CarritoItemId { get; set; }
    public int CarritoId { get; set; }
    public int ProductoId { get; set; }
    public int Cantidad { get; set; }

    public Carrito Carrito { get; set; } = null!;
    public Producto Producto { get; set; } = null!;
}
