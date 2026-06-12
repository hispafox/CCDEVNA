using GestionPedidos.Aplicacion.Abstracciones;
using GestionPedidos.Aplicacion.Comandos;
using GestionPedidos.Aplicacion.Excepciones;
using MediatR;

namespace GestionPedidos.Aplicacion.Manejadores;

public class ActualizarPedidoManejador : IRequestHandler<ActualizarPedidoComando>
{
    private readonly IRepositorioPedidos _pedidos;

    public ActualizarPedidoManejador(IRepositorioPedidos pedidos) => _pedidos = pedidos;

    public async Task Handle(ActualizarPedidoComando peticion, CancellationToken ct)
    {
        var pedido = await _pedidos.ObtenerPorIdAsync(peticion.PedidoId, ct)
            ?? throw new PedidoNoEncontradoException(peticion.PedidoId);

        pedido.Estado = peticion.NuevoEstado;
        await _pedidos.ActualizarAsync(pedido, ct);
    }
}
