namespace SistemaParqueos.Dominio.DTOs.Pago;

public class PagoCrearDto
{
    public int PedidoId { get; set; }
    public string MetodoPago { get; set; } = string.Empty;
    public string? NumeroTarjeta { get; set; }
}
