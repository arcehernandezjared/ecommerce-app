using FluentValidation;
using SistemaParqueos.Dominio.DTOs.Cliente;

namespace SistemaParqueos.LogicaNegocio.Validadores;

public class ClienteActualizarDtoValidator : AbstractValidator<ClienteActualizarDto>
{
    public ClienteActualizarDtoValidator()
    {
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Apellidos).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Correo).NotEmpty().EmailAddress().MaximumLength(254);
        RuleFor(x => x.Telefono).MaximumLength(25);
    }
}
