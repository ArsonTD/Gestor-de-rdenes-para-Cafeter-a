using System.ComponentModel.DataAnnotations;

namespace Cafeteria.Infrastructure.Models
{
    /// <summary>
    /// DTO de respuesta para un producto (incluye el nombre de su categoría).
    /// </summary>
    public class ProductoModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int CategoriaId { get; set; }
        public string CategoriaNombre { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO de entrada para crear o actualizar un producto.
    /// </summary>
    public class CrearProductoModel
    {
        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Range(0, 999999)]
        public decimal Precio { get; set; }

        [Required]
        public int CategoriaId { get; set; }
    }
}
