namespace SistemaParqueos.Dominio.Entidades;

public static class EstadoPedido
{
    public const string Pendiente = "Pendiente";
    public const string Pagado = "Pagado";
    public const string Enviado = "Enviado";
    public const string Entregado = "Entregado";
    public const string Cancelado = "Cancelado";
}

public class Pedido : EntidadAuditable
{
    public int PedidoId { get; set; }
    public int ClienteId { get; set; }
    public int DireccionId { get; set; }
    public DateTime FechaPedido { get; set; }
    public string Estado { get; set; } = EstadoPedido.Pendiente;
    public decimal Subtotal { get; set; }
    public decimal Impuesto { get; set; }
    public decimal Total { get; set; }

    public Cliente Cliente { get; set; } = null!;
    public Direccion Direccion { get; set; } = null!;
    public ICollection<DetallePedido> Detalles { get; set; } = new List<DetallePedido>();
    public ICollection<Pago> Pagos { get; set; } = new List<Pago>();
    public Factura? Factura { get; set; }
}
