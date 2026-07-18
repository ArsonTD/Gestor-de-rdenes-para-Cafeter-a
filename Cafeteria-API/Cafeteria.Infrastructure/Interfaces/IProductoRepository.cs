using Cafeteria.Domain.Entities;
using Cafeteria.Domain.Repository;

namespace Cafeteria.Infrastructure.Interfaces
{
    /// <summary>
    /// Contrato de acceso a datos para <see cref="Producto"/>.
    /// Añade consultas que incluyen la categoría relacionada.
    /// </summary>
    public interface IProductoRepository : IBaseRepository<Producto>
    {
        Task<IEnumerable<Producto>> GetAllWithCategoriaAsync();
        Task<Producto?> GetByIdWithCategoriaAsync(int id);
    }
}
