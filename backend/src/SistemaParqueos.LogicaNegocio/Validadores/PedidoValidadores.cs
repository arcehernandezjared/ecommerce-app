using FluentValidation;
using SistemaParqueos.Dominio.DTOs.Pedido;
using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.LogicaNegocio.Validadores;

public class PedidoCrearDtoValidator : AbstractValidator<PedidoCrearDto>
{
    public PedidoCrearDtoValidator()
    {
        RuleFor(x => x.DireccionId).GreaterThan(0);
    }
}

public class PedidoActualizarEstadoDtoValidator : AbstractValidator<PedidoActualizarEstadoDto>
{
    private static readonly string[] EstadosValidos =
    {
        EstadoPedido.Pendiente, EstadoPedido.Pagado, EstadoPedido.Enviado,
        EstadoPedido.Entregado, EstadoPedido.Cancelado
    };

    public PedidoActualizarEstadoDtoValidator()
    {
        RuleFor(x => x.Estado)
            .NotEmpty()
            .Must(estado => EstadosValidos.Contains(estado))
            .WithMessage($"El estado debe ser uno de: {string.Join(", ", EstadosValidos)}.");
    }
}
