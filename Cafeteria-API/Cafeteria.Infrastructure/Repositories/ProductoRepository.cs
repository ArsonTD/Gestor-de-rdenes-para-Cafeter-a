using Cafeteria.Domain.Entities;
using Cafeteria.Infrastructure.Context;
using Cafeteria.Infrastructure.Core;
using Cafeteria.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cafeteria.Infrastructure.Repositories
{
    /// <summary>
    /// Repositorio concreto de productos. Añade consultas con la categoría relacionada (Include).
    /// </summary>
    public class ProductoRepository : BaseRepository<Producto>, IProductoRepository
    {
        public ProductoRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Producto>> GetAllWithCategoriaAsync()
            => await _entities.AsNoTracking()
                              .Include(p => p.Categoria)
                              .ToListAsync();

        public async Task<Producto?> GetByIdWithCategoriaAsync(int id)
            => await _entities.AsNoTracking()
                              .Include(p => p.Categoria)
                              .FirstOrDefaultAsync(p => p.Id == id);
    }
}
