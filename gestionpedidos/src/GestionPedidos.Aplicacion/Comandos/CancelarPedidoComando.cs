using MediatR;

namespace GestionPedidos.Aplicacion.Comandos;

public record CancelarPedidoComando(int PedidoId) : IRequest;
