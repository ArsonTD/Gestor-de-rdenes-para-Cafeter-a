namespace Cafeteria.Application.Dtos.Producto
{
    /// <summary>
    /// DTO de salida de un producto (incluye el nombre de su categoría).
    /// </summary>
    public class ProductoGetDto : DtoBase
    {
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int CategoriaId { get; set; }
        public string CategoriaNombre { get; set; } = string.Empty;
    }
}
