# Documentación — Capa de Servicio (Application)

> Documento generado por Claude (Anthropic).
> Continuación de la tarea anterior (capas Domain + Infrastructure). Esta entrega agrega la
> **capa de Servicio / Aplicación** siguiendo la estructura de folders solicitada, y se entrega en
> la rama **`feature/application-layer`** (separada de `Developer`).

## 1. Objetivo

Crear la **capa de servicios de negocio** del proyecto de la cafetería, con la estructura de
carpetas indicada (`Contract`, `Core`, `Dtos`, `Services`) y **validaciones para cada campo** de
las entidades asignadas (`Categoria` y `Producto`). La solución debe quedar **funcional**: la API
consume los servicios y estos, a su vez, los repositorios de la capa de Infraestructura.

## 2. Estructura del proyecto `Cafeteria.Application`

```
Cafeteria.Application/                 → Capa de APLICACIÓN / SERVICIO (class library, net10.0)
├─ Contract/                           → Interfaces de cada servicio de negocio
│  ├─ ICategoriaService.cs
│  └─ IProductoService.cs
├─ Core/                               → Objetos comunes (base) de la capa de servicio
│  ├─ IBaseService.cs                  → Contrato CRUD genérico
│  ├─ BaseService.cs                   → Servicio base (manejo uniforme de errores)
│  └─ ServiceResult.cs                 → Resultado base (Success / IsNotFound / Message / Data)
├─ Dtos/                               → Clases con las propiedades que consume cada servicio
│  ├─ DtoBase.cs                       → Base de DTOs (Id)
│  ├─ Categoria/
│  │  ├─ CategoriaGetDto.cs            → Salida
│  │  ├─ CategoriaSaveDto.cs           → Entrada (crear)  + validaciones
│  │  └─ CategoriaUpdateDto.cs         → Entrada (editar) + validaciones
│  └─ Producto/
│     ├─ ProductoGetDto.cs             → Salida
│     ├─ ProductoSaveDto.cs            → Entrada (crear)  + validaciones
│     └─ ProductoUpdateDto.cs          → Entrada (editar) + validaciones
├─ Service/                            → Componentes de servicio de negocio
│  ├─ CategoriaService.cs
│  └─ ProductoService.cs
└─ DependencyInjection.cs              → AddApplication(): registra los servicios en el DI
```

> **Nota sobre `Core` y `Exceptions`:** según el enunciado no eran obligatorias en nuestro caso.
> Se incluyó `Core` (como en la imagen de referencia) porque `ServiceResult` hace la capa
> genuinamente funcional y limpia. No se creó `Exceptions` porque los errores de negocio se
> comunican mediante `ServiceResult.Fail(...)`; las excepciones técnicas ya existen en la capa de
> Infraestructura (tarea anterior).

## 3. Ubicación en la arquitectura por capas

```
Cafeteria-API ─► Cafeteria.Application ─► Cafeteria.Infrastructure ─► Cafeteria.Domain
(Controllers)     (Servicios + DTOs)       (Repositorios + EF Core)     (Entidades)
```

- Los **controladores** ya no dependen de los repositorios: dependen de los **servicios**
  (`ICategoriaService`, `IProductoService`).
- Los **servicios** contienen la **lógica de negocio y las validaciones**, mapean entre DTO y
  entidad, y delegan la persistencia en los **repositorios** de la capa anterior.
- Los **DTOs** se movieron a esta capa (antes vivían en `Infrastructure/Models`, que se eliminó
  para tener una única fuente de verdad de los objetos de transporte).

## 4. Patrón de los servicios

- `IBaseService<TSaveDto, TUpdateDto>` (Core) define el CRUD genérico: `GetAll`, `GetById`,
  `Save`, `Update`, `Remove`, todos devolviendo `ServiceResult`.
- `ICategoriaService` / `IProductoService` (Contract) heredan ese contrato.
- `BaseService` (Core) aporta `ExecuteAsync(...)`, que envuelve cada operación en un try/catch y
  garantiza que cualquier error se traduzca en un `ServiceResult` fallido (sin romper la API).
- `ServiceResult` transporta: `Success`, `IsNotFound`, `Message` y `Data`. Gracias a `IsNotFound`
  el controlador puede devolver **404** frente a **400** sin conocer los detalles internos.

## 5. Validaciones implementadas (por campo)

Las validaciones existen en **dos niveles complementarios**:

1. **DataAnnotations en los DTOs** — validación automática de ASP.NET Core (`[ApiController]`),
   devuelve `400` con el detalle por campo antes de llegar al servicio.
2. **Validación explícita dentro del servicio** — defensa de la lógica de negocio, independiente
   del origen de la llamada.

| Entidad   | Campo         | Reglas                                                                    |
|-----------|---------------|---------------------------------------------------------------------------|
| Categoria | `Nombre`      | Obligatorio · no vacío/espacios · entre 2 y 100 caracteres                 |
| Producto  | `Nombre`      | Obligatorio · no vacío/espacios · entre 2 y 100 caracteres                 |
| Producto  | `Precio`      | Obligatorio · mayor que 0 · máximo 999999                                  |
| Producto  | `CategoriaId` | Obligatorio · mayor que 0 · **la categoría debe existir** (regla negocio)  |

## 6. Endpoints (sin cambios de ruta, ahora servidos por los servicios)

`/api/categorias` y `/api/productos` — GET (todos), GET `{id}`, POST, PUT `{id}`, DELETE `{id}`.

Cuerpos de ejemplo:
```json
// POST /api/categorias
{ "nombre": "Snacks" }

// POST /api/productos
{ "nombre": "Jugo Naranja", "precio": 95.00, "categoriaId": 1 }
```

## 7. Verificación realizada (end-to-end, contra PostgreSQL real)

- ✅ `dotnet build` de la solución (4 proyectos): **0 errores**.
- ✅ `GET /api/categorias` → devuelve las categorías semilla.
- ✅ `POST /api/categorias` válido → 200 con la categoría creada.
- ✅ `POST` categoría con nombre de 1 carácter → **400** "El nombre debe tener entre 2 y 100 caracteres."
- ✅ `POST` categoría con nombre en blanco → **400** "El nombre de la categoría es obligatorio."
- ✅ `POST /api/productos` válido → 200 con el producto y su `categoriaNombre`.
- ✅ `POST` producto con `precio = 0` → **400** (validación de precio).
- ✅ `POST` producto con `categoriaId = 999` → **400** "No existe una categoría con Id 999." (regla de negocio).
- ✅ `GET /api/productos/{id}`, `PUT` y `DELETE` → 200 y reflejan los cambios.
- ✅ `GET`/`DELETE` sobre un Id inexistente → **404** (gracias a `ServiceResult.IsNotFound`).

## 8. Cómo ejecutar

```bash
dotnet build Cafeteria-API.slnx

# (solo la primera vez o si cambió el modelo)
dotnet ef database update \
  --project Cafeteria.Infrastructure/Cafeteria.Infrastructure.csproj \
  --startup-project Cafeteria-API/Cafeteria-API.csproj

dotnet run --project Cafeteria-API/Cafeteria-API.csproj
```

## 9. Decisiones de diseño

- **DTOs por operación** (`Get` / `Save` / `Update`): cada uno expone solo las propiedades que su
  caso de uso necesita, evitando sobre-exposición y validando lo justo.
- **`ServiceResult` en lugar de excepciones para el flujo normal**: los errores esperables
  (validación, no encontrado) no lanzan excepciones; solo los fallos técnicos las usan y quedan
  atrapados en `BaseService.ExecuteAsync`.
- **La capa Application referencia a Infrastructure**: es una concesión pragmática porque las
  interfaces de repositorio se ubicaron en `Infrastructure` en la tarea anterior (según su
  plantilla). Para una arquitectura de cebolla estricta, esas interfaces vivirían en Domain o
  Application; se mantuvo la ubicación previa para no alterar la entrega anterior.
- **Se eliminó `Infrastructure/Models`**: sus DTOs quedaron reemplazados por los DTOs de esta capa,
  dejando una única fuente de verdad.

## 10. Metodología Git

Entregado en la rama **`feature/application-layer`**, creada a partir de `Developer`, tal como se
solicitó (entrega en una rama/folder diferente a la tarea anterior).
