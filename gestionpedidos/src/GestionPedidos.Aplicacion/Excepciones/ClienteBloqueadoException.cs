namespace GestionPedidos.Aplicacion.Excepciones;

public class ClienteBloqueadoException : Exception
{
    public int ClienteId { get; }

    public ClienteBloqueadoException(int clienteId)
        : base($"El cliente {clienteId} esta bloqueado y no puede hacer pedidos.")
    {
        ClienteId = clienteId;
    }
}
