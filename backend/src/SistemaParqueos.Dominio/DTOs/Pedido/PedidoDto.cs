namespace SistemaParqueos.Dominio.DTOs.Pedido;

public class PedidoDto
{
    public int PedidoId { get; set; }
    public int ClienteId { get; set; }
    public string ClienteNombre { get; set; } = string.Empty;
    public int DireccionId { get; set; }
    public string DireccionTexto { get; set; } = string.Empty;
    public DateTime FechaPedido { get; set; }
    public string Estado { get; set; } = string.Empty;
    public decimal Subtotal { get; set; }
    public decimal Impuesto { get; set; }
    public decimal Total { get; set; }
    public List<DetallePedidoDto> Detalles { get; set; } = new();
}
