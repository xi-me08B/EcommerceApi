# EcommerceApi — Actividad 7 (Programación Web I)

API RESTful en ASP.NET Core 8 + PostgreSQL con Patrón Repository, DTOs, LINQ y transacciones.

## Requisitos
- .NET SDK 8
- PostgreSQL 14+ en ejecución

## Ejecución
1. Clonar el repositorio.
2. Editar `appsettings.json` y poner tu usuario/contraseña de PostgreSQL.
3. `dotnet restore`
4. `dotnet run`
5. Abrir `https://localhost:<puerto>/swagger` (la BD y los datos iniciales se crean automáticamente).

## Servicios
| Servicio | Endpoint |
|---|---|
| 1. Catálogo con filtros | `GET /api/productos/buscar?categoriaId=&precioMax=&soloDisponibles=&termino=` |
| 2. Checkout transaccional | `POST /api/pedidos` |
| 3. Analítica | `GET /api/reportes/resumen-ecommerce` |

## Ejemplo POST /api/pedidos
```json
{
  "clienteNombre": "Ana Pérez",
  "clienteEmail": "ana@correo.com",
  "items": [ { "productoId": 3, "cantidad": 2 }, { "productoId": 4, "cantidad": 1 } ]
}
```

## Arquitectura
`Models` (POCO) · `DTOs` · `Interfaces` · `Repositories` (EF Core/LINQ) · `Services` (negocio) · `Controllers/Api` (HTTP delgado).
