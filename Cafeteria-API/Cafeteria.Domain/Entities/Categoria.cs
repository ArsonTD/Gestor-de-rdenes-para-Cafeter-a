using System.ComponentModel.DataAnnotations;
using Cafeteria.Domain.Core;

namespace Cafeteria.Domain.Entities
{
    /// <summary>
    /// Categoría a la que pertenecen los productos de la cafetería (ej. Bebidas, Postres).
    /// </summary>
    public class Categoria : BaseEntity
    {
        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        // Relación uno-a-muchos: una categoría tiene muchos productos.
        public ICollection<Producto> Productos { get; set; } = new List<Producto>();
    }
}
