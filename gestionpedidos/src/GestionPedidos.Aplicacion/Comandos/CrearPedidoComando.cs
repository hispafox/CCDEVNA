using MediatR;

namespace GestionPedidos.Aplicacion.Comandos;

public record CrearLineaPedidoDto(string NombreProducto, int Cantidad, decimal PrecioUnitario);

public record CrearPedidoComando(int ClienteId, List<CrearLineaPedidoDto> Lineas) : IRequest<int>;
