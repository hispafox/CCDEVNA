using GestionPedidos.Dominio.Enumeraciones;
using MediatR;

namespace GestionPedidos.Aplicacion.Comandos;

public record ActualizarPedidoComando(int PedidoId, EstadoPedido NuevoEstado) : IRequest;
