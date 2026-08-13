namespace SistemaParqueos.Dominio.DTOs.Carrito;

public class CarritoItemDto
{
    public int CarritoItemId { get; set; }
    public int ProductoId { get; set; }
    public string ProductoNombre { get; set; } = string.Empty;
    public string? ProductoImagenUrl { get; set; }
    public decimal PrecioUnitario { get; set; }
    public int Cantidad { get; set; }
    public int StockDisponible { get; set; }
    public decimal Subtotal { get; set; }
}
