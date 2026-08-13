using FluentValidation;
using SistemaParqueos.Dominio.DTOs.Categoria;

namespace SistemaParqueos.LogicaNegocio.Validadores;

public class CategoriaCrearDtoValidator : AbstractValidator<CategoriaCrearDto>
{
    public CategoriaCrearDtoValidator()
    {
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Descripcion).MaximumLength(500);
    }
}

public class CategoriaActualizarDtoValidator : AbstractValidator<CategoriaActualizarDto>
{
    public CategoriaActualizarDtoValidator()
    {
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Descripcion).MaximumLength(500);
    }
}
