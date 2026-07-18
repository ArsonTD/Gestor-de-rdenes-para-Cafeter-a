namespace Cafeteria.Application.Dtos.Categoria
{
    /// <summary>
    /// DTO de salida de una categoría (lo que devuelve el servicio).
    /// </summary>
    public class CategoriaGetDto : DtoBase
    {
        public string Nombre { get; set; } = string.Empty;
    }
}
