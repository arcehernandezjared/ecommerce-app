namespace SistemaParqueos.Dominio.Entidades;

public class Factura : EntidadAuditable
{
    public int FacturaId { get; set; }
    public int PedidoId { get; set; }
    public DateTime FechaFactura { get; set; }
    public decimal MontoTotal { get; set; }

    public Pedido Pedido { get; set; } = null!;
}
