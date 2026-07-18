using System.ComponentModel.DataAnnotations;

namespace Cafeteria.Infrastructure.Models
{
    /// <summary>
    /// DTO de respuesta para una categoría (lo que expone la API).
    /// </summary>
    public class CategoriaModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO de entrada para crear o actualizar una categoría.
    /// </summary>
    public class CrearCategoriaModel
    {
        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;
    }
}
