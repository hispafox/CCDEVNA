using FluentValidation;
using GestionPedidos.Aplicacion.Comandos;

namespace GestionPedidos.Aplicacion.Validadores;

public class CrearPedidoValidador : AbstractValidator<CrearPedidoComando>
{
    public CrearPedidoValidador()
    {
        RuleFor(x => x.ClienteId)
            .GreaterThan(0)
            .WithMessage("El ClienteId debe ser mayor que cero.");

        RuleFor(x => x.Lineas)
            .NotEmpty()
            .WithMessage("El pedido debe tener al menos una linea.");

        RuleForEach(x => x.Lineas).ChildRules(linea =>
        {
            linea.RuleFor(l => l.NombreProducto).NotEmpty();
            linea.RuleFor(l => l.Cantidad).GreaterThan(0);
            linea.RuleFor(l => l.PrecioUnitario).GreaterThanOrEqualTo(0);
        });
    }
}
