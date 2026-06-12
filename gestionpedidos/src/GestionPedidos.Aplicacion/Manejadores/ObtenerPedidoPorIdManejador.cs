using GestionPedidos.Aplicacion.Abstracciones;
using GestionPedidos.Aplicacion.Consultas;
using GestionPedidos.Aplicacion.Excepciones;
using GestionPedidos.Dominio.Entidades;
using MediatR;

namespace GestionPedidos.Aplicacion.Manejadores;

public class ObtenerPedidoPorIdManejador : IRequestHandler<ObtenerPedidoPorIdConsulta, Pedido>
{
    private readonly IRepositorioPedidos _pedidos;

    public ObtenerPedidoPorIdManejador(IRepositorioPedidos pedidos) => _pedidos = pedidos;

    public async Task<Pedido> Handle(ObtenerPedidoPorIdConsulta peticion, CancellationToken ct)
    {
        return await _pedidos.ObtenerPorIdAsync(peticion.PedidoId, ct)
            ?? throw new PedidoNoEncontradoException(peticion.PedidoId);
    }
}
