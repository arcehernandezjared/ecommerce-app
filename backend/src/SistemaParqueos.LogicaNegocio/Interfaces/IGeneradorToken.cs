namespace SistemaParqueos.LogicaNegocio.Interfaces;

public interface IGeneradorToken
{
    (string Token, DateTime ExpiraEn) Generar(int usuarioId, string correo, string rol, int? clienteId, string nombre);
}
