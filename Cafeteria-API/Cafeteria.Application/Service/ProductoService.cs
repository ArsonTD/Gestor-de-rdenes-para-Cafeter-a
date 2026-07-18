using Cafeteria.Application.Contract;
using Cafeteria.Application.Core;
using Cafeteria.Application.Dtos.Producto;
using Cafeteria.Infrastructure.Interfaces;
using ProductoEntity = Cafeteria.Domain.Entities.Producto;

namespace Cafeteria.Application.Service
{
    /// <summary>
    /// Servicio de negocio de productos. Valida cada campo (incluida la existencia de la
    /// categoría relacionada), mapea DTO ↔ entidad y delega la persistencia en el repositorio.
    /// </summary>
    public class ProductoService : BaseService, IProductoService
    {
        private readonly IProductoRepository _productoRepository;
        private readonly ICategoriaRepository _categoriaRepository;

        public ProductoService(
            IProductoRepository productoRepository,
            ICategoriaRepository categoriaRepository)
        {
            _productoRepository = productoRepository;
            _categoriaRepository = categoriaRepository;
        }

        public Task<ServiceResult> GetAll() => ExecuteAsync(async () =>
        {
            var productos = await _productoRepository.GetAllWithCategoriaAsync();
            return ServiceResult.Ok(productos.Select(Map).ToList());
        });

        public Task<ServiceResult> GetById(int id) => ExecuteAsync(async () =>
        {
            var producto = await _productoRepository.GetByIdWithCategoriaAsync(id);
            if (producto is null)
                return ServiceResult.NotFound($"No existe un producto con Id {id}.");

            return ServiceResult.Ok(Map(producto));
        });

        public Task<ServiceResult> Save(ProductoSaveDto dto) => ExecuteAsync(async () =>
        {
            var error = await ValidarAsync(dto.Nombre, dto.Precio, dto.CategoriaId);
            if (error is not null)
                return ServiceResult.Fail(error);

            var producto = new ProductoEntity
            {
                Nombre = dto.Nombre.Trim(),
                Precio = dto.Precio,
                CategoriaId = dto.CategoriaId
            };
            await _productoRepository.AddAsync(producto);

            var creado = await _productoRepository.GetByIdWithCategoriaAsync(producto.Id);
            return ServiceResult.Ok(Map(creado!), "Producto creado correctamente.");
        });

        public Task<ServiceResult> Update(int id, ProductoUpdateDto dto) => ExecuteAsync(async () =>
        {
            var error = await ValidarAsync(dto.Nombre, dto.Precio, dto.CategoriaId);
            if (error is not null)
                return ServiceResult.Fail(error);

            var producto = await _productoRepository.GetByIdAsync(id);
            if (producto is null)
                return ServiceResult.NotFound($"No existe un producto con Id {id}.");

            producto.Nombre = dto.Nombre.Trim();
            producto.Precio = dto.Precio;
            producto.CategoriaId = dto.CategoriaId;
            await _productoRepository.UpdateAsync(producto);

            var actualizado = await _productoRepository.GetByIdWithCategoriaAsync(id);
            return ServiceResult.Ok(Map(actualizado!), "Producto actualizado correctamente.");
        });

        public Task<ServiceResult> Remove(int id) => ExecuteAsync(async () =>
        {
            if (!await _productoRepository.ExistsAsync(id))
                return ServiceResult.NotFound($"No existe un producto con Id {id}.");

            await _productoRepository.DeleteAsync(id);
            return ServiceResult.Ok(message: "Producto eliminado correctamente.");
        });

        // -------- Validaciones de campo --------
        private async Task<string?> ValidarAsync(string? nombre, decimal precio, int categoriaId)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return "El nombre del producto es obligatorio.";

            var limpio = nombre.Trim();
            if (limpio.Length < 2)
                return "El nombre debe tener al menos 2 caracteres.";
            if (limpio.Length > 100)
                return "El nombre no puede superar los 100 caracteres.";

            if (precio <= 0)
                return "El precio debe ser mayor que 0.";
            if (precio > 999999)
                return "El precio no puede superar 999999.";

            if (categoriaId <= 0)
                return "Debe indicar una categoría válida.";
            if (!await _categoriaRepository.ExistsAsync(categoriaId))
                return $"No existe una categoría con Id {categoriaId}.";

            return null;
        }

        // -------- Mapeo entidad -> DTO --------
        private static ProductoGetDto Map(ProductoEntity p) => new()
        {
            Id = p.Id,
            Nombre = p.Nombre,
            Precio = p.Precio,
            CategoriaId = p.CategoriaId,
            CategoriaNombre = p.Categoria?.Nombre ?? string.Empty
        };
    }
}
