using Cafeteria.Infrastructure.Context;
using Cafeteria.Infrastructure.Interfaces;
using Cafeteria.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Cafeteria.Infrastructure
{
    /// <summary>
    /// Registro centralizado de la capa de Infraestructura en el contenedor de dependencias.
    /// Así la capa de presentación (API) no conoce EF Core ni las implementaciones concretas.
    /// </summary>
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(connectionString));

            services.AddScoped<ICategoriaRepository, CategoriaRepository>();
            services.AddScoped<IProductoRepository, ProductoRepository>();

            return services;
        }
    }
}
