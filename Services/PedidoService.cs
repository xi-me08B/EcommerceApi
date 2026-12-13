using EcommerceApi.DTOs;
using EcommerceApi.Interfaces;

namespace EcommerceApi.Services;

/// <summary>Capa de lógica de negocio: normaliza la solicitud antes de persistir.</summary>
public class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _repo;
    public PedidoService(IPedidoRepository repo) => _repo = repo;

    public async Task<(bool Exito, string Error, int CodigoHttp, PedidoConfirmadoDto? Resultado)>
        CrearPedidoAsync(CrearPedidoDto dto)
    {
        // Regla de negocio: si el mismo producto viene repetido, se consolida en una sola línea
        // (así la validación de stock considera la cantidad total real).
        var itemsConsolidados = dto.Items
            .GroupBy(i => i.ProductoId)
            .Select(g => new ItemPedidoRequestDto(g.Key, g.Sum(x => x.Cantidad)))
            .ToList();

        if (itemsConsolidados.Any(i => i.Cantidad > 1000))
            return (false, "La cantidad total por producto no puede superar 1000 unidades.", 400, null);

        var normalizado = dto with
        {
            ClienteNombre = dto.ClienteNombre.Trim(),
            ClienteEmail = dto.ClienteEmail.Trim().ToLowerInvariant(),
            Items = itemsConsolidados
        };

        return await _repo.ProcesarPedidoAsync(normalizado);
    }
}
