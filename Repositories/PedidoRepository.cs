using Microsoft.EntityFrameworkCore;
using EcommerceApi.Data;
using EcommerceApi.DTOs;
using EcommerceApi.Interfaces;
using EcommerceApi.Models;

namespace EcommerceApi.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly ApplicationDbContext _context;
    public PedidoRepository(ApplicationDbContext context) => _context = context;

    public async Task<(bool Exito, string Error, int CodigoHttp, PedidoConfirmadoDto? Resultado)>
        ProcesarPedidoAsync(CrearPedidoDto dto)
    {
        await using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            var pedido = new Pedido
            {
                Fecha = DateTime.UtcNow,
                ClienteNombre = dto.ClienteNombre,
                ClienteEmail = dto.ClienteEmail
            };

            decimal total = 0m;
            int totalArticulos = 0;

            foreach (var item in dto.Items)
            {
                // Se consulta el producto REAL en BD (con tracking para poder descontar stock)
                var producto = await _context.Productos.FirstOrDefaultAsync(p => p.Id == item.ProductoId);

                if (producto is null)
                {
                    await tx.RollbackAsync();
                    return (false, $"El producto con Id {item.ProductoId} no existe.", 404, null);
                }

                if (producto.Stock < item.Cantidad)
                {
                    await tx.RollbackAsync();
                    return (false,
                        $"Stock insuficiente para '{producto.Nombre}'. Disponible: {producto.Stock}, solicitado: {item.Cantidad}.",
                        409, null);
                }

                // ZERO TRUST: el precio sale de la BD, jamás del cliente
                var subtotal = producto.Precio * item.Cantidad;

                producto.Stock -= item.Cantidad;

                pedido.Detalles.Add(new DetallePedido
                {
                    ProductoId = producto.Id,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = producto.Precio,
                    Subtotal = subtotal
                });

                total += subtotal;
                totalArticulos += item.Cantidad;
            }

            pedido.Total = total;
            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();
            await tx.CommitAsync();

            return (true, string.Empty, 201,
                new PedidoConfirmadoDto(pedido.Id, pedido.Fecha, pedido.ClienteNombre, pedido.Total, totalArticulos));
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }
}
