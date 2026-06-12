using GestionPedidos.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace GestionPedidos.Infraestructura.Persistencia;

public class ContextoBd : DbContext
{
    public ContextoBd(DbContextOptions<ContextoBd> opciones) : base(opciones) { }

    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<LineaPedido> LineasPedido => Set<LineaPedido>();
    public DbSet<Cliente> Clientes => Set<Cliente>();

    protected override void OnModelCreating(ModelBuilder modelo)
    {
        modelo.Entity<Pedido>()
            .Ignore(p => p.Total);

        modelo.Entity<LineaPedido>()
            .Ignore(l => l.TotalLinea)
            .Property(l => l.PrecioUnitario).HasPrecision(18, 2);

        modelo.Entity<Cliente>().HasData(
            new Cliente { Id = 1, Nombre = "Bazar Norte", Correo = "facturacion@bazarnorte.test", Bloqueado = false },
            new Cliente { Id = 2, Nombre = "Tienda Sur", Correo = "compras@tiendasur.test", Bloqueado = false });
    }
}
