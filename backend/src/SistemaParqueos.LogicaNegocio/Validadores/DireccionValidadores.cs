using FluentValidation;
using SistemaParqueos.Dominio.DTOs.Direccion;

namespace SistemaParqueos.LogicaNegocio.Validadores;

public class DireccionCrearDtoValidator : AbstractValidator<DireccionCrearDto>
{
    public DireccionCrearDtoValidator()
    {
        RuleFor(x => x.Etiqueta).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Linea1).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Linea2).MaximumLength(200);
        RuleFor(x => x.Ciudad).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Provincia).NotEmpty().MaximumLength(100);
        RuleFor(x => x.CodigoPostal).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Pais).NotEmpty().MaximumLength(100);
    }
}

public class DireccionActualizarDtoValidator : AbstractValidator<DireccionActualizarDto>
{
    public DireccionActualizarDtoValidator()
    {
        RuleFor(x => x.Etiqueta).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Linea1).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Linea2).MaximumLength(200);
        RuleFor(x => x.Ciudad).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Provincia).NotEmpty().MaximumLength(100);
        RuleFor(x => x.CodigoPostal).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Pais).NotEmpty().MaximumLength(100);
    }
}
