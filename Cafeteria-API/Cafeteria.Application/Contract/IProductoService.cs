using Cafeteria.Application.Core;
using Cafeteria.Application.Dtos.Producto;

namespace Cafeteria.Application.Contract
{
    /// <summary>
    /// Contrato del servicio de negocio de productos.
    /// </summary>
    public interface IProductoService : IBaseService<ProductoSaveDto, ProductoUpdateDto>
    {
    }
}
