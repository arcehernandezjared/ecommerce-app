namespace SistemaParqueos.Dominio.DTOs.Carrito;

public class CarritoDto
{
    public int CarritoId { get; set; }
    public int ClienteId { get; set; }
    public List<CarritoItemDto> Items { get; set; } = new();
    public decimal Total { get; set; }
}
