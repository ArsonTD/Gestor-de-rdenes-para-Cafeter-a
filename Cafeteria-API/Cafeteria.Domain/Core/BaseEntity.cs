namespace Cafeteria.Domain.Core
{
    /// <summary>
    /// Entidad base de la que heredan todas las entidades del dominio.
    /// Centraliza la clave primaria para reutilizarla en el repositorio genérico.
    /// </summary>
    public abstract class BaseEntity
    {
        public int Id { get; set; }
    }
}
