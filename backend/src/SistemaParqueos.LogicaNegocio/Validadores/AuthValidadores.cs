using FluentValidation;
using SistemaParqueos.Dominio.DTOs.Auth;

namespace SistemaParqueos.LogicaNegocio.Validadores;

public class RegistroDtoValidator : AbstractValidator<RegistroDto>
{
    public RegistroDtoValidator()
    {
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Apellidos).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Correo).NotEmpty().EmailAddress().MaximumLength(254);
        RuleFor(x => x.Telefono).MaximumLength(25);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6).MaximumLength(100);
    }
}

public class LoginDtoValidator : AbstractValidator<LoginDto>
{
    public LoginDtoValidator()
    {
        RuleFor(x => x.Correo).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}
