using GestionPedidos.Aplicacion.Abstracciones;
using GestionPedidos.Aplicacion.Comandos;
using GestionPedidos.Aplicacion.Excepciones;
using GestionPedidos.Dominio.Entidades;
using MediatR;

namespace GestionPedidos.Aplicacion.Manejadores;

public class CrearPedidoManejador : IRequestHandler<CrearPedidoComando, int>
{
    private readonly IRepositorioPedidos _pedidos;
    private readonly IRepositorioClientes _clientes;
    private readonly IServicioCorreo _correo;
    private readonly IServicioPago _pago;
    private readonly IReloj _reloj;

    public CrearPedidoManejador(
        IRepositorioPedidos pedidos,
        IRepositorioClientes clientes,
        IServicioCorreo correo,
        IServicioPago pago,
        IReloj reloj)
    {
        _pedidos = pedidos;
        _clientes = clientes;
        _correo = correo;
        _pago = pago;
        _reloj = reloj;
    }

    public async Task<int> Handle(CrearPedidoComando peticion, CancellationToken ct)
    {
        var cliente = await _clientes.ObtenerPorIdAsync(peticion.ClienteId, ct)
            ?? throw new ClienteNoEncontradoException(peticion.ClienteId);

        if (cliente.Bloqueado)
            throw new ClienteBloqueadoException(cliente.Id);

        var pedido = new Pedido
        {
            ClienteId = cliente.Id,
            CreadoEn = _reloj.Ahora.UtcDateTime,
            Lineas = peticion.Lineas
                .Select(l => new LineaPedido
                {
                    NombreProducto = l.NombreProducto,
                    Cantidad = l.Cantidad,
                    PrecioUnitario = l.PrecioUnitario
                })
                .ToList()
        };

        var pagado = await _pago.CobrarAsync(cliente.Id, pedido.Total, ct);
        if (!pagado)
            throw new PagoRechazadoException(cliente.Id, pedido.Total);

        var id = await _pedidos.AgregarAsync(pedido, ct);

        await _correo.EnviarAsync(
            cliente.Correo,
            "Pedido recibido",
            $"Tu pedido {id} se ha recibido.",
            ct);

        return id;
    }
}
