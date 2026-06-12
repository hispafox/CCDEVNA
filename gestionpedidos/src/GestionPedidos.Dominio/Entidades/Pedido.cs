using GestionPedidos.Dominio.Enumeraciones;

namespace GestionPedidos.Dominio.Entidades;

public class Pedido
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }
    public List<LineaPedido> Lineas { get; set; } = new();
    public EstadoPedido Estado { get; set; } = EstadoPedido.Pendiente;
    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;

    public decimal Total => Lineas.Sum(l => l.TotalLinea);
}
