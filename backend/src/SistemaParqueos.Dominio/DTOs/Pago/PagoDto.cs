namespace SistemaParqueos.Dominio.DTOs.Pago;

public class PagoDto
{
    public int PagoId { get; set; }
    public int PedidoId { get; set; }
    public string MetodoPago { get; set; } = string.Empty;
    public decimal MontoPagado { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string ReferenciaTransaccion { get; set; } = string.Empty;
    public DateTime FechaPago { get; set; }
}
