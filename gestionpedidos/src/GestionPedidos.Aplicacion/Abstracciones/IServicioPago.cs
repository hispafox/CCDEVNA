namespace GestionPedidos.Aplicacion.Abstracciones;

public interface IServicioPago
{
    Task<bool> CobrarAsync(int clienteId, decimal importe, CancellationToken ct);
}
