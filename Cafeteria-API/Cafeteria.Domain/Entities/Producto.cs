using System.ComponentModel.DataAnnotations;
using Cafeteria.Domain.Core;

namespace Cafeteria.Domain.Entities
{
    /// <summary>
    /// Producto ofertado en la cafetería. Pertenece a una única categoría.
    /// </summary>
    public class Producto : BaseEntity
    {
        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        public decimal Precio { get; set; }

        // Clave foránea hacia Categoria.
        public int CategoriaId { get; set; }

        // Propiedad de navegación.
        public Categoria? Categoria { get; set; }
    }
}
