namespace GestionPedidos.Aplicacion.Abstracciones;

public interface IServicioCorreo
{
    Task EnviarAsync(string destino, string asunto, string cuerpo, CancellationToken ct);
}
