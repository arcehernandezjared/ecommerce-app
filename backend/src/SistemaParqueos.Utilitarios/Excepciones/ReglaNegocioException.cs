namespace SistemaParqueos.Utilitarios.Excepciones;

public class ReglaNegocioException : Exception
{
    public List<string> Errores { get; }

    public ReglaNegocioException(string mensaje) : base(mensaje)
    {
        Errores = new List<string> { mensaje };
    }

    public ReglaNegocioException(string mensaje, List<string> errores) : base(mensaje)
    {
        Errores = errores;
    }
}
