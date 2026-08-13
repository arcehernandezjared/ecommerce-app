namespace SistemaParqueos.Dominio.DTOs.Carrito;

public class CarritoAgregarItemDto
{
    public int ProductoId { get; set; }
    public int Cantidad { get; set; } = 1;
}
