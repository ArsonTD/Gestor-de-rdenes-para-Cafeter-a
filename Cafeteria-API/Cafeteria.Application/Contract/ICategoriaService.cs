using Cafeteria.Application.Core;
using Cafeteria.Application.Dtos.Categoria;

namespace Cafeteria.Application.Contract
{
    /// <summary>
    /// Contrato del servicio de negocio de categorías.
    /// </summary>
    public interface ICategoriaService : IBaseService<CategoriaSaveDto, CategoriaUpdateDto>
    {
    }
}
