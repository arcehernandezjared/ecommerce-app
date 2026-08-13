namespace SistemaParqueos.Dominio.DTOs.Factura;

public class FacturaDto
{
    public int FacturaId { get; set; }
    public int PedidoId { get; set; }
    public DateTime FechaFactura { get; set; }
    public decimal MontoTotal { get; set; }
}
