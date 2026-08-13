using FluentValidation;
using SistemaParqueos.Dominio.DTOs.Pago;

namespace SistemaParqueos.LogicaNegocio.Validadores;

public class PagoCrearDtoValidator : AbstractValidator<PagoCrearDto>
{
    public PagoCrearDtoValidator()
    {
        RuleFor(x => x.PedidoId).GreaterThan(0);
        RuleFor(x => x.MetodoPago).NotEmpty().MaximumLength(50);
        RuleFor(x => x.NumeroTarjeta).MaximumLength(25);
    }
}
