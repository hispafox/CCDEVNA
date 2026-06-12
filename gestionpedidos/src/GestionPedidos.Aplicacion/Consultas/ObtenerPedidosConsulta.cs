using GestionPedidos.Dominio.Entidades;
using MediatR;

namespace GestionPedidos.Aplicacion.Consultas;

public record ObtenerPedidosConsulta() : IRequest<IReadOnlyList<Pedido>>;
