namespace Cafeteria.Application.Core
{
    /// <summary>
    /// Servicio base. Centraliza el manejo uniforme de errores para que cada servicio
    /// concreto no repita el mismo try/catch en cada operación.
    /// </summary>
    public abstract class BaseService
    {
        /// <summary>
        /// Ejecuta una operación de negocio capturando cualquier excepción no controlada
        /// y devolviéndola como un <see cref="ServiceResult"/> fallido.
        /// </summary>
        protected static async Task<ServiceResult> ExecuteAsync(Func<Task<ServiceResult>> operation)
        {
            try
            {
                return await operation();
            }
            catch (Exception ex)
            {
                return ServiceResult.Fail($"Ocurrió un error al procesar la solicitud: {ex.Message}");
            }
        }
    }
}
