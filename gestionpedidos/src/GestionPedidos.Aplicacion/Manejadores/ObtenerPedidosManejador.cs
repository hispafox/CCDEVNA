using GestionPedidos.Aplicacion.Abstracciones;
using GestionPedidos.Aplicacion.Consultas;
using GestionPedidos.Dominio.Entidades;
using MediatR;

namespace GestionPedidos.Aplicacion.Manejadores;

public class ObtenerPedidosManejador : IRequestHandler<ObtenerPedidosConsulta, IReadOnlyList<Pedido>>
{
    private readonly IRepositorioPedidos _pedidos;

    public ObtenerPedidosManejador(IRepositorioPedidos pedidos) => _pedidos = pedidos;

    public Task<IReadOnlyList<Pedido>> Handle(ObtenerPedidosConsulta peticion, CancellationToken ct)
        => _pedidos.ObtenerTodosAsync(ct);
}
