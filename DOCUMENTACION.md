# Documentación — Gestor de Órdenes para Cafetería (API)

> Documento generado por Claude (Anthropic) como parte de la entrega de la actividad.
> Describe la arquitectura por capas implementada sobre el proyecto **Cafeteria-API**.

## 1. Objetivo de la actividad

Continuación de la tarea anterior. Se partía de una **Web API monolítica** (todo dentro del
proyecto `Cafeteria-API`) y se solicitó separar la solución en las capas de **Dominio** e
**Infraestructura** (acceso a datos), aplicando el **patrón Repository**, y dejando una API
funcional que consuma dichas capas.

La estructura sigue el modelo de referencia entregado (proyecto `School.Domain` /
`School.Infrastructure`), aterrizado al dominio de la cafetería (entidades `Categoria` y
`Producto`).

## 2. Estructura de la solución

La solución (`Cafeteria-API.slnx`) contiene **tres proyectos**:

```
Cafeteria-API/
├─ Cafeteria-API.slnx                 → Solución (3 proyectos)
│
├─ Cafeteria-API/                     → Capa de PRESENTACIÓN (Web API, net10.0)
│  ├─ Controllers/
│  │  ├─ CategoriasController.cs       → CRUD de categorías (consume ICategoriaRepository)
│  │  └─ ProductosController.cs        → CRUD de productos  (consume IProductoRepository)
│  ├─ Program.cs                       → Arranque + builder.Services.AddInfrastructure(...)
│  ├─ appsettings.json                 → Cadena de conexión "DefaultConnection"
│  └─ Cafeteria-API.csproj             → Referencia a Domain e Infrastructure
│
├─ Cafeteria.Domain/                  → Capa de DOMINIO (class library, net10.0, sin dependencias)
│  ├─ Core/
│  │  └─ BaseEntity.cs                 → Clase base con la Id común
│  ├─ Entities/
│  │  ├─ Categoria.cs                  → Entidad Categoria : BaseEntity
│  │  └─ Producto.cs                   → Entidad Producto  : BaseEntity (FK a Categoria)
│  └─ Repository/
│     └─ IBaseRepository.cs            → Contrato genérico CRUD (patrón Repository)
│
└─ Cafeteria.Infrastructure/          → Capa de INFRAESTRUCTURA / ACCESO A DATOS (class library, net10.0)
   ├─ Context/
   │  └─ AppDbContext.cs               → DbContext de EF Core (PostgreSQL) + Fluent API + seed
   ├─ Core/
   │  └─ BaseRepository.cs             → Implementación genérica de IBaseRepository sobre EF Core
   ├─ Interfaces/
   │  ├─ ICategoriaRepository.cs       → Contrato específico de Categoria
   │  └─ IProductoRepository.cs        → Contrato específico de Producto (+ consultas con Include)
   ├─ Repositories/
   │  ├─ CategoriaRepository.cs        → Implementación concreta
   │  └─ ProductoRepository.cs         → Implementación concreta (Include Categoria)
   ├─ Models/                          → DTOs (lo que expone/recibe la API)
   │  ├─ CategoriaModel.cs             → CategoriaModel + CrearCategoriaModel
   │  └─ ProductoModel.cs              → ProductoModel + CrearProductoModel
   ├─ Exceptions/
   │  ├─ CategoriaException.cs         → Excepción de dominio de categorías
   │  └─ ProductoException.cs          → Excepción de dominio de productos
   ├─ Migrations/                      → Migraciones EF Core (InitialCreate)
   └─ DependencyInjection.cs           → AddInfrastructure(): registra DbContext + repositorios
```

Cumple los elementos obligatorios pedidos: **Repositorio**, **Modelos (DTOs)**, **Entidades** y
**Contexto**.

## 3. Flujo de dependencias (arquitectura en cebolla / onion)

```
   Cafeteria-API  ──referencia──►  Cafeteria.Infrastructure  ──referencia──►  Cafeteria.Domain
   (Presentación)                  (Acceso a datos / EF Core)                 (Núcleo, sin dependencias)
```

- **Domain** no depende de nadie. Contiene las entidades y el contrato `IBaseRepository`.
- **Infrastructure** depende solo de Domain. Implementa el acceso a datos con EF Core + Npgsql.
- **API** depende de ambas, pero **no conoce EF Core directamente**: se conecta a través de la
  extensión `AddInfrastructure()` y consume los repositorios por sus **interfaces**.

Esto permite cambiar el motor de persistencia (por ejemplo, de PostgreSQL a SQL Server) tocando
únicamente la capa de Infraestructura.

## 4. Patrón Repository

- `IBaseRepository<TEntity>` (Domain) define las operaciones CRUD genéricas:
  `GetAllAsync`, `GetByIdAsync`, `AddAsync`, `UpdateAsync`, `DeleteAsync`, `ExistsAsync`.
- `BaseRepository<TEntity>` (Infrastructure) las implementa una sola vez usando `DbSet<TEntity>`.
- `ICategoriaRepository` / `IProductoRepository` heredan del contrato genérico y añaden lo
  específico. `IProductoRepository` agrega `GetAllWithCategoriaAsync` y
  `GetByIdWithCategoriaAsync` (usan `Include` para traer la categoría relacionada).
- Los repositorios concretos (`CategoriaRepository`, `ProductoRepository`) heredan de
  `BaseRepository` y solo escriben lo que les es propio → **sin duplicar código CRUD**.

## 5. Modelo de datos

| Entidad     | Campos                                             | Relación                     |
|-------------|----------------------------------------------------|------------------------------|
| `Categoria` | `Id`, `Nombre` (máx. 100)                           | 1 categoría → N productos    |
| `Producto`  | `Id`, `Nombre` (máx. 100), `Precio` (decimal 10,2), `CategoriaId` (FK) | N productos → 1 categoría |

Configuración en `AppDbContext.OnModelCreating`:
- `Precio` como `decimal(10,2)`.
- Relación 1-N con `OnDelete(DeleteBehavior.Restrict)` (no se borra una categoría con productos).
- Datos semilla: categorías `Bebidas` (Id 1) y `Postres` (Id 2).

## 6. Endpoints de la API

Base: `http://localhost:5287` (HTTP) · `https://localhost:7024` (HTTPS).

### Categorías — `/api/categorias`
| Método | Ruta                    | Descripción                     |
|--------|-------------------------|---------------------------------|
| GET    | `/api/categorias`       | Lista todas las categorías      |
| GET    | `/api/categorias/{id}`  | Obtiene una categoría por Id    |
| POST   | `/api/categorias`       | Crea una categoría              |
| PUT    | `/api/categorias/{id}`  | Actualiza una categoría         |
| DELETE | `/api/categorias/{id}`  | Elimina una categoría           |

### Productos — `/api/productos`
| Método | Ruta                   | Descripción                                   |
|--------|------------------------|-----------------------------------------------|
| GET    | `/api/productos`       | Lista productos (incluye nombre de categoría) |
| GET    | `/api/productos/{id}`  | Obtiene un producto por Id                    |
| POST   | `/api/productos`       | Crea un producto (valida que la FK exista)    |
| PUT    | `/api/productos/{id}`  | Actualiza un producto                         |
| DELETE | `/api/productos/{id}`  | Elimina un producto                           |

Ejemplo de cuerpo para crear un producto:
```json
{ "nombre": "Cafe Latte", "precio": 150.50, "categoriaId": 1 }
```

## 7. Configuración y ejecución

**Requisitos:** .NET SDK 10, PostgreSQL en `localhost:5432`.

Cadena de conexión (`appsettings.json`):
```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=cafeteria_db;Username=postgres;Password=..."
}
```

**Pasos:**
```bash
# 1. Restaurar / compilar la solución
dotnet build Cafeteria-API.slnx

# 2. Crear/actualizar la base de datos (las migraciones viven en Infrastructure)
dotnet ef database update \
  --project Cafeteria.Infrastructure/Cafeteria.Infrastructure.csproj \
  --startup-project Cafeteria-API/Cafeteria-API.csproj

# 3. Ejecutar la API
dotnet run --project Cafeteria-API/Cafeteria-API.csproj
```

> Nota: como el `DbContext` está en la capa de Infraestructura, los comandos de `dotnet ef`
> requieren `--project` (proyecto que contiene las migraciones) y `--startup-project` (la API,
> que aporta la cadena de conexión).

## 8. Verificación realizada (end-to-end)

Se probó la solución completa con la base de datos real:

- ✅ `dotnet build` de la solución: **0 errores**.
- ✅ `dotnet ef database update`: base creada + datos semilla insertados.
- ✅ `GET /api/categorias` → `[{"id":1,"nombre":"Bebidas"},{"id":2,"nombre":"Postres"}]`
- ✅ `POST /api/productos` → 201, producto creado con `categoriaNombre` resuelto.
- ✅ `GET /api/productos` → devuelve el producto con su categoría (Include).
- ✅ `PUT /api/productos/1` → 204 y el `GET` posterior refleja el cambio.
- ✅ `POST` con `categoriaId` inexistente → **400** con mensaje de validación.

Esto confirma que la API consume correctamente las capas de Dominio e Infraestructura.

## 9. Decisiones de diseño

- **`BaseEntity`** centraliza la `Id`, requisito del repositorio genérico
  (`where TEntity : BaseEntity`).
- **DTOs (`Models`) separados de las entidades**: la API nunca expone las entidades de EF
  directamente, evitando ciclos de serialización (Categoria ↔ Producto) y sobre-exposición.
- **`AddInfrastructure()`** encapsula el registro del `DbContext` y de los repositorios, de modo
  que `Program.cs` no referencia EF Core ni las clases concretas.
- **`AsNoTracking()`** en las consultas de solo lectura para mejor rendimiento.
- **Migraciones movidas a Infrastructure**: coherente con la ubicación del `DbContext`. La
  migración original del monolito (`Cafeteria_API.Migrations`) se regeneró como
  `Cafeteria.Infrastructure.Migrations.InitialCreate`.

## 10. Metodología Git

Trabajo realizado sobre la rama **`Developer`** (equivalente a *develop*), según lo indicado en la
actividad. Aunque no se exige Pull Request, se mantiene la rama de trabajo separada de `main`.
