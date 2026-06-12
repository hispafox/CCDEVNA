using GestionPedidos.Dominio.Entidades;

namespace GestionPedidos.Aplicacion.Abstracciones;

public interface IRepositorioClientes
{
    Task<Cliente?> ObtenerPorIdAsync(int id, CancellationToken ct);
}
