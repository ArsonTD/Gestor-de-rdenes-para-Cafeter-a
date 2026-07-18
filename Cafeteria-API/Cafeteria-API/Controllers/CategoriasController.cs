using Cafeteria.Application.Contract;
using Cafeteria.Application.Core;
using Cafeteria.Application.Dtos.Categoria;
using Microsoft.AspNetCore.Mvc;

namespace Cafeteria_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriasController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [HttpGet]
        public async Task<IActionResult> GetCategorias()
            => ToResponse(await _categoriaService.GetAll());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoria(int id)
            => ToResponse(await _categoriaService.GetById(id));

        [HttpPost]
        public async Task<IActionResult> CrearCategoria(CategoriaSaveDto dto)
            => ToResponse(await _categoriaService.Save(dto));

        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarCategoria(int id, CategoriaUpdateDto dto)
            => ToResponse(await _categoriaService.Update(id, dto));

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarCategoria(int id)
            => ToResponse(await _categoriaService.Remove(id));

        // Traduce el resultado del servicio al código HTTP correspondiente.
        private IActionResult ToResponse(ServiceResult result)
        {
            if (result.Success)
                return Ok(result.Data ?? result.Message);

            return result.IsNotFound
                ? NotFound(result.Message)
                : BadRequest(result.Message);
        }
    }
}
