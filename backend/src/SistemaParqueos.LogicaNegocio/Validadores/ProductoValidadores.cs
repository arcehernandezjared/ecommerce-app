using FluentValidation;
using SistemaParqueos.Dominio.DTOs.Producto;

namespace SistemaParqueos.LogicaNegocio.Validadores;

public class ProductoCrearDtoValidator : AbstractValidator<ProductoCrearDto>
{
    public ProductoCrearDtoValidator()
    {
        RuleFor(x => x.CategoriaId).GreaterThan(0);
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Descripcion).MaximumLength(1000);
        RuleFor(x => x.Sku).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Precio).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Stock).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ImagenUrl).MaximumLength(500);
        RuleFor(x => x.Color).MaximumLength(30);
    }
}

public class ProductoActualizarDtoValidator : AbstractValidator<ProductoActualizarDto>
{
    public ProductoActualizarDtoValidator()
    {
        RuleFor(x => x.CategoriaId).GreaterThan(0);
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Descripcion).MaximumLength(1000);
        RuleFor(x => x.Sku).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Precio).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Stock).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ImagenUrl).MaximumLength(500);
        RuleFor(x => x.Color).MaximumLength(30);
    }
}
