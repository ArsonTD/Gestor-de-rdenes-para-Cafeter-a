namespace Cafeteria.Infrastructure.Exceptions
{
    /// <summary>
    /// Excepción específica de la gestión de productos en la capa de acceso a datos.
    /// </summary>
    public class ProductoException : Exception
    {
        public ProductoException(string message) : base(message)
        {
        }

        public ProductoException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
