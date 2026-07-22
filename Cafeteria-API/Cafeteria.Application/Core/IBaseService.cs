namespace Cafeteria.Application.Core
{
    /// <summary>
    /// Contrato genérico de un servicio de negocio con operaciones CRUD.
    /// </summary>
    /// <typeparam name="TSaveDto">DTO de entrada para crear.</typeparam>
    /// <typeparam name="TUpdateDto">DTO de entrada para actualizar.</typeparam>
    public interface IBaseService<TSaveDto, TUpdateDto>
    {
        Task<ServiceResult> GetAll();
        Task<ServiceResult> GetById(int id);
        Task<ServiceResult> Save(TSaveDto dto);
        Task<ServiceResult> Update(int id, TUpdateDto dto);
        Task<ServiceResult> Remove(int id);
    }
}
