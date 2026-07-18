using System.ComponentModel.DataAnnotations;

namespace Cafeteria.Application.Dtos.Categoria
{
    /// <summary>
    /// DTO de entrada para actualizar una categoría. Incluye la Id y las validaciones de cada campo.
    /// </summary>
    public class CategoriaUpdateDto : DtoBase
    {
        [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
        public string Nombre { get; set; } = string.Empty;
    }
}
