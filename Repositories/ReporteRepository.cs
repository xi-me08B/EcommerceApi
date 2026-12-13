using Microsoft.EntityFrameworkCore;
using EcommerceApi.Data;
using EcommerceApi.DTOs;
using EcommerceApi.Interfaces;

namespace EcommerceApi.Repositories;

public class ReporteRepository : IReporteRepository
{
    private readonly ApplicationDbContext _context;
    public ReporteRepository(ApplicationDbContext context) => _context = context;

    public async Task<ResumenEcommerceDto> ObtenerResumenAnaliticoAsync()
    {
        // Agregaciones traducidas a SQL (SUM / COUNT). El cast a decimal? evita error con tabla vacía.
        var ingresos = await _context.Pedidos.AsNoTracking().SumAsync(p => (decimal?)p.Total) ?? 0m;
        var totalPedidos = await _context.Pedidos.AsNoTracking().CountAsync();

        var top = await _context.DetallesPedido.AsNoTracking()
            .GroupBy(d => new { d.ProductoId, d.Producto.Nombre })
            .Select(g => new TopProductoDto(
                g.Key.ProductoId,
                g.Key.Nombre,
                g.Sum(x => x.Cantidad),
                g.Sum(x => x.Subtotal)))
            .OrderByDescending(t => t.CantidadVendida)
            .Take(3)
            .ToListAsync();

        var alertas = await _context.Productos.AsNoTracking()
            .Where(p => p.Stock <= 5)
            .OrderBy(p => p.Stock)
            .Select(p => new StockCriticoDto(p.Id, p.Nombre, p.Stock))
            .ToListAsync();

        return new ResumenEcommerceDto(ingresos, totalPedidos, top, alertas);
    }
}
