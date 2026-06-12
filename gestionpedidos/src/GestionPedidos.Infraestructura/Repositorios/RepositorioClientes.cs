using GestionPedidos.Aplicacion.Abstracciones;
using GestionPedidos.Dominio.Entidades;
using GestionPedidos.Infraestructura.Persistencia;

namespace GestionPedidos.Infraestructura.Repositorios;

public class RepositorioClientes : IRepositorioClientes
{
    private readonly ContextoBd _bd;

    public RepositorioClientes(ContextoBd bd) => _bd = bd;

    public async Task<Cliente?> ObtenerPorIdAsync(int id, CancellationToken ct)
        => await _bd.Clientes.FindAsync(new object[] { id }, ct);
}
