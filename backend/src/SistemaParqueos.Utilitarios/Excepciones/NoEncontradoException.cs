namespace SistemaParqueos.Utilitarios.Excepciones;

public class NoEncontradoException : Exception
{
    public NoEncontradoException(string mensaje) : base(mensaje)
    {
    }
}
