using GestionPedidos.Dominio.Enumeraciones;

namespace GestionPedidos.Aplicacion.Excepciones;

public class EstadoPedidoInvalidoException : Exception
{
    public int PedidoId { get; }
    public EstadoPedido Estado { get; }

    public EstadoPedidoInvalidoException(int pedidoId, EstadoPedido estado)
        : base($"El pedido {pedidoId} esta en estado {estado} y no admite esa operacion.")
    {
        PedidoId = pedidoId;
        Estado = estado;
    }
}
