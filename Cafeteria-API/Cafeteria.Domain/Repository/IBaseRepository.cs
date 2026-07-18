using Cafeteria.Domain.Core;

namespace Cafeteria.Domain.Repository
{
    /// <summary>
    /// Contrato genérico de acceso a datos (patrón Repository).
    /// Lo define el Dominio; lo implementa la Infraestructura.
    /// </summary>
    /// <typeparam name="TEntity">Entidad del dominio que hereda de <see cref="BaseEntity"/>.</typeparam>
    public interface IBaseRepository<TEntity> where TEntity : BaseEntity
    {
        Task<IEnumerable<TEntity>> GetAllAsync();
        Task<TEntity?> GetByIdAsync(int id);
        Task<TEntity> AddAsync(TEntity entity);
        Task UpdateAsync(TEntity entity);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
