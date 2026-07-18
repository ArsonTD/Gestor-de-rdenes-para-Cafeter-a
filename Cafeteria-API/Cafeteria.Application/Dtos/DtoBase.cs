namespace Cafeteria.Application.Dtos
{
    /// <summary>
    /// Base común de todos los DTOs. Expone la clave identificadora.
    /// </summary>
    public abstract class DtoBase
    {
        public int Id { get; set; }
    }
}
