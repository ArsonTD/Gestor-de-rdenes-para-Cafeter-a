using Cafeteria.Domain.Entities;
using Cafeteria.Infrastructure.Interfaces;
using Cafeteria.Infrastructure.Models;
using Microsoft.AspNetCore.Mvc;

namespace Cafeteria_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaRepository _categoriaRepository;

        public CategoriasController(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoriaModel>>> GetCategorias()
        {
            var categorias = await _categoriaRepository.GetAllAsync();

            var resultado = categorias.Select(c => new CategoriaModel
            {
                Id = c.Id,
                Nombre = c.Nombre
            });

            return Ok(resultado);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CategoriaModel>> GetCategoria(int id)
        {
            var categoria = await _categoriaRepository.GetByIdAsync(id);

            if (categoria is null)
                return NotFound();

            return Ok(new CategoriaModel
            {
                Id = categoria.Id,
                Nombre = categoria.Nombre
            });
        }

        [HttpPost]
        public async Task<ActionResult<CategoriaModel>> CrearCategoria(CrearCategoriaModel dto)
        {
            var categoria = new Categoria
            {
                Nombre = dto.Nombre
            };

            await _categoriaRepository.AddAsync(categoria);

            var resultado = new CategoriaModel
            {
                Id = categoria.Id,
                Nombre = categoria.Nombre
            };

            return CreatedAtAction(nameof(GetCategoria), new { id = categoria.Id }, resultado);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarCategoria(int id, CrearCategoriaModel dto)
        {
            var categoria = await _categoriaRepository.GetByIdAsync(id);

            if (categoria is null)
                return NotFound();

            categoria.Nombre = dto.Nombre;
            await _categoriaRepository.UpdateAsync(categoria);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarCategoria(int id)
        {
            if (!await _categoriaRepository.ExistsAsync(id))
                return NotFound();

            await _categoriaRepository.DeleteAsync(id);

            return NoContent();
        }
    }
}
