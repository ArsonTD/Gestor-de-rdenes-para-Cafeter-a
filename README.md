# Gestor de Órdenes para Cafetería — API

API REST en **.NET 10** para la gestión de productos y categorías de una cafetería,
construida con una **arquitectura por capas** (Onion / Clean Architecture) sobre
**Entity Framework Core** y **PostgreSQL**.

## Arquitectura

```
Cafeteria-API (Presentación) ─► Cafeteria.Application (Servicios) ─► Cafeteria.Infrastructure (Datos) ─► Cafeteria.Domain (Entidades)
```

| Proyecto | Responsabilidad |
|---|---|
| **Cafeteria.Domain** | Entidades (`Categoria`, `Producto`), `BaseEntity` y el contrato genérico `IBaseRepository`. |
| **Cafeteria.Infrastructure** | `AppDbContext` (EF Core + PostgreSQL), repositorios, migraciones e inyección de dependencias. |
| **Cafeteria.Application** | Servicios de negocio, DTOs y validaciones de cada campo (`ServiceResult`, `Contract`, `Service`). |
| **Cafeteria-API** | Controladores REST que consumen los servicios. |

## Requisitos

- .NET SDK 10
- PostgreSQL en `localhost:5432`

## Puesta en marcha

```bash
# 1. Compilar
dotnet build Cafeteria-API/Cafeteria-API.slnx

# 2. Crear/actualizar la base de datos
dotnet ef database update \
  --project Cafeteria-API/Cafeteria.Infrastructure/Cafeteria.Infrastructure.csproj \
  --startup-project Cafeteria-API/Cafeteria-API/Cafeteria-API.csproj

# 3. Ejecutar la API
dotnet run --project Cafeteria-API/Cafeteria-API/Cafeteria-API.csproj
```

## Endpoints

| Recurso | Rutas |
|---|---|
| Categorías | `GET/POST /api/categorias`, `GET/PUT/DELETE /api/categorias/{id}` |
| Productos | `GET/POST /api/productos`, `GET/PUT/DELETE /api/productos/{id}` |

## Validaciones

- **Categoria.Nombre**: obligatorio, entre 2 y 100 caracteres.
- **Producto.Nombre**: obligatorio, entre 2 y 100 caracteres.
- **Producto.Precio**: mayor que 0 y hasta 999999.
- **Producto.CategoriaId**: obligatorio y la categoría debe existir.
