namespace SistemaParqueos.Dominio.Entidades;

public class Cliente : EntidadAuditable
{
    public int ClienteId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public bool Activo { get; set; } = true;

    public Usuario? Usuario { get; set; }
    public ICollection<Direccion> Direcciones { get; set; } = new List<Direccion>();
    public Carrito? Carrito { get; set; }
    public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
