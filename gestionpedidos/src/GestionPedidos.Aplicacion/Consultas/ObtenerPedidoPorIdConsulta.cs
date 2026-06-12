using GestionPedidos.Dominio.Entidades;
using MediatR;

namespace GestionPedidos.Aplicacion.Consultas;

public record ObtenerPedidoPorIdConsulta(int PedidoId) : IRequest<Pedido>;
