namespace Cafeteria.Infrastructure.Exceptions
{
    /// <summary>
    /// Excepción específica de la gestión de categorías en la capa de acceso a datos.
    /// </summary>
    public class CategoriaException : Exception
    {
        public CategoriaException(string message) : base(message)
        {
        }

        public CategoriaException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
