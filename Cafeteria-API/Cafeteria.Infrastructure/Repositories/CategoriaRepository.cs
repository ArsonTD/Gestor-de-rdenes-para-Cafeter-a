using Cafeteria.Domain.Entities;
using Cafeteria.Infrastructure.Context;
using Cafeteria.Infrastructure.Core;
using Cafeteria.Infrastructure.Interfaces;

namespace Cafeteria.Infrastructure.Repositories
{
    /// <summary>
    /// Repositorio concreto de categorías. Hereda el CRUD genérico de <see cref="BaseRepository{TEntity}"/>.
    /// </summary>
    public class CategoriaRepository : BaseRepository<Categoria>, ICategoriaRepository
    {
        public CategoriaRepository(AppDbContext context) : base(context)
        {
        }
    }
}
