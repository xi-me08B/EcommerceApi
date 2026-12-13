using EcommerceApi.Models;

namespace EcommerceApi.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext ctx)
    {
        if (ctx.Categorias.Any()) return;

        var electronica = new Categoria { Nombre = "Electrónica" };
        var accesorios  = new Categoria { Nombre = "Accesorios" };
        var hogar       = new Categoria { Nombre = "Hogar" };

        ctx.Categorias.AddRange(electronica, accesorios, hogar);

        ctx.Productos.AddRange(
            new Producto { Nombre = "Laptop Gamer 15\"",     Precio = 7500.00m, Stock = 10, Categoria = electronica },
            new Producto { Nombre = "Smartphone X200",       Precio = 3200.50m, Stock = 25, Categoria = electronica },
            new Producto { Nombre = "Audífonos Bluetooth",   Precio = 250.00m,  Stock = 40, Categoria = accesorios },
            new Producto { Nombre = "Mouse Inalámbrico",     Precio = 85.90m,   Stock = 60, Categoria = accesorios },
            new Producto { Nombre = "Teclado Mecánico",      Precio = 320.00m,  Stock = 8,  Categoria = accesorios },
            new Producto { Nombre = "Cargador USB-C 65W",    Precio = 120.00m,  Stock = 4,  Categoria = accesorios },
            new Producto { Nombre = "Lámpara LED Escritorio",Precio = 95.00m,   Stock = 0,  Categoria = hogar },
            new Producto { Nombre = "Cafetera Eléctrica",    Precio = 410.00m,  Stock = 15, Categoria = hogar }
        );
        await ctx.SaveChangesAsync();
    }
}
