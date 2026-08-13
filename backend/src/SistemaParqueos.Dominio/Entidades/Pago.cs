namespace SistemaParqueos.Dominio.Entidades;

public static class EstadoPago
{
    public const string Aprobado = "Aprobado";
    public const string Rechazado = "Rechazado";
}

public class Pago : EntidadAuditable
{
    public int PagoId { get; set; }
    public int PedidoId { get; set; }
    public string MetodoPago { get; set; } = string.Empty;
    public decimal MontoPagado { get; set; }
    public string Estado { get; set; } = EstadoPago.Aprobado;
    public string ReferenciaTransaccion { get; set; } = string.Empty;
    public DateTime FechaPago { get; set; }

    public Pedido Pedido { get; set; } = null!;
}
