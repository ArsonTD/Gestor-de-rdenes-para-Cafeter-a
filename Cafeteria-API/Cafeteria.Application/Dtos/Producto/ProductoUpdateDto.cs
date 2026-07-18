using System.ComponentModel.DataAnnotations;

namespace Cafeteria.Application.Dtos.Producto
{
    /// <summary>
    /// DTO de entrada para actualizar un producto. Incluye la Id y las validaciones de cada campo.
    /// </summary>
    public class ProductoUpdateDto : DtoBase
    {
        [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El precio es obligatorio.")]
        [Range(0.01, 999999, ErrorMessage = "El precio debe ser mayor que 0 y menor o igual a 999999.")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "La categoría es obligatoria.")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe indicar una categoría válida.")]
        public int CategoriaId { get; set; }
    }
}
