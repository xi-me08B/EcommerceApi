using Microsoft.AspNetCore.Mvc;
using EcommerceApi.Interfaces;

namespace EcommerceApi.Controllers.Api;

[ApiController]
[Route("api/reportes")]
public class ReportesApiController : ControllerBase
{
    private readonly IReporteRepository _repo;
    public ReportesApiController(IReporteRepository repo) => _repo = repo;

    // SERVICIO 3: GET /api/reportes/resumen-ecommerce
    [HttpGet("resumen-ecommerce")]
    public async Task<IActionResult> ResumenEcommerce()
        => Ok(await _repo.ObtenerResumenAnaliticoAsync());
}
