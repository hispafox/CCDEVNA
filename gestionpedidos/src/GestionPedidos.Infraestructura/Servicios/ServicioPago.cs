using GestionPedidos.Aplicacion.Abstracciones;
using Microsoft.Extensions.Logging;

namespace GestionPedidos.Infraestructura.Servicios;

public class ServicioPago : IServicioPago
{
    private readonly ILogger<ServicioPago> _registro;

    public ServicioPago(ILogger<ServicioPago> registro) => _registro = registro;

    public Task<bool> CobrarAsync(int clienteId, decimal importe, CancellationToken ct)
    {
        _registro.LogInformation(
            "[pago simulado] clienteId={ClienteId} importe={Importe}", clienteId, importe);
        return Task.FromResult(true);
    }
}
