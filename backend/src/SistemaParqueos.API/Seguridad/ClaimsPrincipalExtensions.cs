using System.Security.Claims;
using SistemaParqueos.Utilitarios.Excepciones;

namespace SistemaParqueos.API.Seguridad;

public static class ClaimsPrincipalExtensions
{
    public static int ClienteId(this ClaimsPrincipal usuario)
    {
        var valor = usuario.FindFirstValue("clienteId");
        if (string.IsNullOrEmpty(valor) || !int.TryParse(valor, out var clienteId))
            throw new ReglaNegocioException("El usuario autenticado no tiene un cliente asociado.");

        return clienteId;
    }
}
