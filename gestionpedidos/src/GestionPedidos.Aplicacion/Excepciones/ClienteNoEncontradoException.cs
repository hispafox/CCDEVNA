namespace GestionPedidos.Aplicacion.Excepciones;

public class ClienteNoEncontradoException : Exception
{
    public int ClienteId { get; }

    public ClienteNoEncontradoException(int clienteId)
        : base($"No se encontro el cliente {clienteId}.")
    {
        ClienteId = clienteId;
    }
}
