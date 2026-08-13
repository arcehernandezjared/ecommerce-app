using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using SistemaParqueos.LogicaNegocio.Interfaces;

namespace SistemaParqueos.API.Seguridad;

public class GeneradorTokenJwt : IGeneradorToken
{
    private readonly IConfiguration _configuracion;

    public GeneradorTokenJwt(IConfiguration configuracion)
    {
        _configuracion = configuracion;
    }

    public (string Token, DateTime ExpiraEn) Generar(int usuarioId, string correo, string rol, int? clienteId, string nombre)
    {
        var jwt = _configuracion.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
        var credenciales = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, usuarioId.ToString()),
            new(ClaimTypes.NameIdentifier, usuarioId.ToString()),
            new(ClaimTypes.Email, correo),
            new(ClaimTypes.Role, rol),
            new("nombre", nombre)
        };

        if (clienteId.HasValue)
            claims.Add(new Claim("clienteId", clienteId.Value.ToString()));

        var expiraMinutos = int.Parse(jwt["ExpiraMinutos"] ?? "120");
        var expiraEn = DateTime.UtcNow.AddMinutes(expiraMinutos);

        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],
            claims: claims,
            expires: expiraEn,
            signingCredentials: credenciales);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiraEn);
    }
}
