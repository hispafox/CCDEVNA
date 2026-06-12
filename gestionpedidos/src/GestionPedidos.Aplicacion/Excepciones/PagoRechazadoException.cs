namespace GestionPedidos.Aplicacion.Excepciones;

public class PagoRechazadoException : Exception
{
    public int ClienteId { get; }
    public decimal Importe { get; }

    public PagoRechazadoException(int clienteId, decimal importe)
        : base($"El pago de {importe} del cliente {clienteId} fue rechazado.")
    {
        ClienteId = clienteId;
        Importe = importe;
    }
}
