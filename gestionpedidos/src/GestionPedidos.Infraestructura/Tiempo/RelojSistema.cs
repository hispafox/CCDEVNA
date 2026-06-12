using GestionPedidos.Aplicacion.Abstracciones;

namespace GestionPedidos.Infraestructura.Tiempo;

public class RelojSistema : IReloj
{
    public DateTimeOffset Ahora => DateTimeOffset.UtcNow;
}
