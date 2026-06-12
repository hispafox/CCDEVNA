using GestionPedidos.Aplicacion.Abstracciones;
using Microsoft.Extensions.Logging;

namespace GestionPedidos.Infraestructura.Servicios;

public class ServicioCorreo : IServicioCorreo
{
    private readonly ILogger<ServicioCorreo> _registro;

    public ServicioCorreo(ILogger<ServicioCorreo> registro) => _registro = registro;

    public Task EnviarAsync(string destino, string asunto, string cuerpo, CancellationToken ct)
    {
        _registro.LogInformation(
            "[correo simulado] destino={Destino} asunto={Asunto} cuerpo={Cuerpo}",
            destino, asunto, cuerpo);
        return Task.CompletedTask;
    }
}
