using Microsoft.AspNetCore.Mvc;
using EcommerceApi.DTOs;
using EcommerceApi.Interfaces;

namespace EcommerceApi.Controllers.Api;

[ApiController]
[Route("api/pedidos")]
public class PedidosApiController : ControllerBase
{
    private readonly IPedidoService _service;
    public PedidosApiController(IPedidoService service) => _service = service;

    // SERVICIO 2: POST /api/pedidos
    [HttpPost]
    [ProducesResponseType(typeof(PedidoConfirmadoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Crear([FromBody] CrearPedidoDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var (exito, error, codigo, resultado) = await _service.CrearPedidoAsync(dto);

        if (exito)
            return Created($"/api/pedidos/{resultado!.PedidoId}", resultado);

        return codigo switch
        {
            404 => NotFound(new { mensaje = error }),
            409 => Conflict(new { mensaje = error }),
            _   => BadRequest(new { mensaje = error })
        };
    }
}
