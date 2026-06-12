using GestionPedidos.Dominio.Entidades;

namespace GestionPedidos.Aplicacion.Abstracciones;

public interface IRepositorioPedidos
{
    Task<Pedido?> ObtenerPorIdAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<Pedido>> ObtenerTodosAsync(CancellationToken ct);
    Task<int> AgregarAsync(Pedido pedido, CancellationToken ct);
    Task ActualizarAsync(Pedido pedido, CancellationToken ct);
    Task EliminarAsync(int id, CancellationToken ct);
}
