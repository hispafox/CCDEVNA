namespace GestionPedidos.Aplicacion.Excepciones;

public class PedidoNoEncontradoException : Exception
{
    public int PedidoId { get; }

    public PedidoNoEncontradoException(int pedidoId)
        : base($"No se encontro el pedido {pedidoId}.")
    {
        PedidoId = pedidoId;
    }
}
