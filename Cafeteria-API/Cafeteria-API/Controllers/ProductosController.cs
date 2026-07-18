using Cafeteria.Domain.Entities;
using Cafeteria.Infrastructure.Interfaces;
using Cafeteria.Infrastructure.Models;
using Microsoft.AspNetCore.Mvc;

namespace Cafeteria_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly IProductoRepository _productoRepository;
        private readonly ICategoriaRepository _categoriaRepository;

        public ProductosController(
            IProductoRepository productoRepository,
            ICategoriaRepository categoriaRepository)
        {
            _productoRepository = productoRepository;
            _categoriaRepository = categoriaRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductoModel>>> GetProductos()
        {
            var productos = await _productoRepository.GetAllWithCategoriaAsync();

            var resultado = productos.Select(p => new ProductoModel
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Precio = p.Precio,
                CategoriaId = p.CategoriaId,
                CategoriaNombre = p.Categoria != null ? p.Categoria.Nombre : string.Empty
            });

            return Ok(resultado);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductoModel>> GetProducto(int id)
        {
            var producto = await _productoRepository.GetByIdWithCategoriaAsync(id);

            if (producto is null)
                return NotFound();

            return Ok(new ProductoModel
            {
                Id = producto.Id,
                Nombre = producto.Nombre,
                Precio = producto.Precio,
                CategoriaId = producto.CategoriaId,
                CategoriaNombre = producto.Categoria != null ? producto.Categoria.Nombre : string.Empty
            });
        }

        [HttpPost]
        public async Task<ActionResult<ProductoModel>> CrearProducto(CrearProductoModel dto)
        {
            var categoria = await _categoriaRepository.GetByIdAsync(dto.CategoriaId);
            if (categoria is null)
                return BadRequest($"No existe una categoría con Id {dto.CategoriaId}.");

            var producto = new Producto
            {
                Nombre = dto.Nombre,
                Precio = dto.Precio,
                CategoriaId = dto.CategoriaId
            };

            await _productoRepository.AddAsync(producto);

            var resultado = new ProductoModel
            {
                Id = producto.Id,
                Nombre = producto.Nombre,
                Precio = producto.Precio,
                CategoriaId = producto.CategoriaId,
                CategoriaNombre = categoria.Nombre
            };

            return CreatedAtAction(nameof(GetProducto), new { id = producto.Id }, resultado);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarProducto(int id, CrearProductoModel dto)
        {
            var producto = await _productoRepository.GetByIdAsync(id);

            if (producto is null)
                return NotFound();

            if (!await _categoriaRepository.ExistsAsync(dto.CategoriaId))
                return BadRequest($"No existe una categoría con Id {dto.CategoriaId}.");

            producto.Nombre = dto.Nombre;
            producto.Precio = dto.Precio;
            producto.CategoriaId = dto.CategoriaId;

            await _productoRepository.UpdateAsync(producto);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarProducto(int id)
        {
            if (!await _productoRepository.ExistsAsync(id))
                return NotFound();

            await _productoRepository.DeleteAsync(id);

            return NoContent();
        }
    }
}
