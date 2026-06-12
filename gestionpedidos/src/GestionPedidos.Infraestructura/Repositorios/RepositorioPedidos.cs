using GestionPedidos.Aplicacion.Abstracciones;
using GestionPedidos.Dominio.Entidades;
using GestionPedidos.Infraestructura.Persistencia;
using Microsoft.EntityFrameworkCore;

namespace GestionPedidos.Infraestructura.Repositorios;

public class RepositorioPedidos : IRepositorioPedidos
{
    private readonly ContextoBd _bd;

    public RepositorioPedidos(ContextoBd bd) => _bd = bd;

    public async Task<Pedido?> ObtenerPorIdAsync(int id, CancellationToken ct)
        => await _bd.Pedidos
            .Include(p => p.Lineas)
            .Include(p => p.Cliente)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IReadOnlyList<Pedido>> ObtenerTodosAsync(CancellationToken ct)
        => await _bd.Pedidos
            .Include(p => p.Lineas)
            .Include(p => p.Cliente)
            .ToListAsync(ct);

    public async Task<int> AgregarAsync(Pedido pedido, CancellationToken ct)
    {
        _bd.Pedidos.Add(pedido);
        await _bd.SaveChangesAsync(ct);
        return pedido.Id;
    }

    public async Task ActualizarAsync(Pedido pedido, CancellationToken ct)
    {
        _bd.Pedidos.Update(pedido);
        await _bd.SaveChangesAsync(ct);
    }

    public async Task EliminarAsync(int id, CancellationToken ct)
    {
        var existente = await _bd.Pedidos.FindAsync(new object[] { id }, ct);
        if (existente is null) return;
        _bd.Pedidos.Remove(existente);
        await _bd.SaveChangesAsync(ct);
    }
}
