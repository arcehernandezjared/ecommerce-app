using FluentValidation;
using SistemaParqueos.Dominio.DTOs.Carrito;

namespace SistemaParqueos.LogicaNegocio.Validadores;

public class CarritoAgregarItemDtoValidator : AbstractValidator<CarritoAgregarItemDto>
{
    public CarritoAgregarItemDtoValidator()
    {
        RuleFor(x => x.ProductoId).GreaterThan(0);
        RuleFor(x => x.Cantidad).GreaterThan(0);
    }
}

public class CarritoActualizarItemDtoValidator : AbstractValidator<CarritoActualizarItemDto>
{
    public CarritoActualizarItemDtoValidator()
    {
        RuleFor(x => x.Cantidad).GreaterThan(0);
    }
}
