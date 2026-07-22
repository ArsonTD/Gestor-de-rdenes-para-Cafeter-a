using Cafeteria.Application.Contract;
using Cafeteria.Application.Core;
using Cafeteria.Application.Dtos.Producto;
using Microsoft.AspNetCore.Mvc;

namespace Cafeteria_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly IProductoService _productoService;

        public ProductosController(IProductoService productoService)
        {
            _productoService = productoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetProductos()
            => ToResponse(await _productoService.GetAll());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProducto(int id)
            => ToResponse(await _productoService.GetById(id));

        [HttpPost]
        public async Task<IActionResult> CrearProducto(ProductoSaveDto dto)
            => ToResponse(await _productoService.Save(dto));

        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarProducto(int id, ProductoUpdateDto dto)
            => ToResponse(await _productoService.Update(id, dto));

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarProducto(int id)
            => ToResponse(await _productoService.Remove(id));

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
