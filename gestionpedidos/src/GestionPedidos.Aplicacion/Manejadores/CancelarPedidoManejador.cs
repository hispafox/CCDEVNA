using GestionPedidos.Aplicacion.Abstracciones;
using GestionPedidos.Aplicacion.Comandos;
using GestionPedidos.Aplicacion.Excepciones;
using GestionPedidos.Dominio.Enumeraciones;
using MediatR;

namespace GestionPedidos.Aplicacion.Manejadores;

public class CancelarPedidoManejador : IRequestHandler<CancelarPedidoComando>
{
    private readonly IRepositorioPedidos _pedidos;

    public CancelarPedidoManejador(IRepositorioPedidos pedidos) => _pedidos = pedidos;

    public async Task Handle(CancelarPedidoComando peticion, CancellationToken ct)
    {
        var pedido = await _pedidos.ObtenerPorIdAsync(peticion.PedidoId, ct)
            ?? throw new PedidoNoEncontradoException(peticion.PedidoId);

        if (pedido.Estado is not (EstadoPedido.Pendiente or EstadoPedido.Confirmado))
            throw new EstadoPedidoInvalidoException(pedido.Id, pedido.Estado);

        pedido.Estado = EstadoPedido.Cancelado;
        await _pedidos.ActualizarAsync(pedido, ct);
    }
}
