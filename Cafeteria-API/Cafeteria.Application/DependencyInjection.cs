using Cafeteria.Application.Contract;
using Cafeteria.Application.Service;
using Microsoft.Extensions.DependencyInjection;

namespace Cafeteria.Application
{
    /// <summary>
    /// Registro centralizado de la capa de Aplicación (servicios de negocio) en el contenedor DI.
    /// </summary>
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<ICategoriaService, CategoriaService>();
            services.AddScoped<IProductoService, ProductoService>();

            return services;
        }
    }
}
