using Cafeteria.Domain.Entities;
using Cafeteria.Domain.Repository;

namespace Cafeteria.Infrastructure.Interfaces
{
    /// <summary>
    /// Contrato de acceso a datos para <see cref="Categoria"/>.
    /// Hereda las operaciones CRUD genéricas de <see cref="IBaseRepository{TEntity}"/>.
    /// </summary>
    public interface ICategoriaRepository : IBaseRepository<Categoria>
    {
    }
}
