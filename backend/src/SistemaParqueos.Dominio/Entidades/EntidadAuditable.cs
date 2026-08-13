namespace SistemaParqueos.Dominio.Entidades;

public abstract class EntidadAuditable
{
    public DateTime CreadoEn { get; set; }
    public string? CreadoPor { get; set; }
    public DateTime? ActualizadoEn { get; set; }
    public string? ActualizadoPor { get; set; }
    public byte[] RowVer { get; set; } = Array.Empty<byte>();
}
