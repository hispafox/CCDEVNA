using GestionPedidos.Aplicacion.Abstracciones;
using GestionPedidos.Aplicacion.Comandos;
using GestionPedidos.Aplicacion.Consultas;
using GestionPedidos.Aplicacion.Excepciones;
using GestionPedidos.Dominio.Entidades;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GestionPedidos.Api.Controllers;

[ApiController]
[Route("api/pedidos")]
public class PedidosController : ControllerBase
{
    private readonly IMediator _mediador;

    public PedidosController(IMediator mediador) => _mediador = mediador;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Pedido>>> ObtenerTodos(CancellationToken ct)
    {
        var pedidos = await _mediador.Send(new ObtenerPedidosConsulta(), ct);
        return Ok(pedidos);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Pedido>> ObtenerPorId(int id, CancellationToken ct)
    {
        try
        {
            var pedido = await _mediador.Send(new ObtenerPedidoPorIdConsulta(id), ct);
            return Ok(pedido);
        }
        catch (PedidoNoEncontradoException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpPost]
    public async Task<ActionResult<int>> Crear(
        [FromBody] CrearPedidoComando comando,
        CancellationToken ct)
    {
        try
        {
            var id = await _mediador.Send(comando, ct);
            return CreatedAtAction(nameof(ObtenerPorId), new { id }, id);
        }
        catch (ClienteNoEncontradoException ex)
        {
            return UnprocessableEntity(new { mensaje = ex.Message });
        }
        catch (ClienteBloqueadoException ex)
        {
            return UnprocessableEntity(new { mensaje = ex.Message });
        }
        catch (PagoRechazadoException ex)
        {
            return StatusCode(StatusCodes.Status402PaymentRequired, new { mensaje = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(
        int id,
        [FromBody] ActualizarPedidoComando cuerpo,
        CancellationToken ct)
    {
        if (id != cuerpo.PedidoId)
            return BadRequest(new { mensaje = "El id de la ruta y el PedidoId del cuerpo no coinciden." });

        try
        {
            await _mediador.Send(cuerpo, ct);
            return NoContent();
        }
        catch (PedidoNoEncontradoException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct)
    {
        try
        {
            await _mediador.Send(new ObtenerPedidoPorIdConsulta(id), ct);
        }
        catch (PedidoNoEncontradoException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }

        // Por simplicidad pedagogica delegamos en el repositorio directamente.
        var repositorio = HttpContext.RequestServices.GetRequiredService<IRepositorioPedidos>();
        await repositorio.EliminarAsync(id, ct);
        return NoContent();
    }
}
