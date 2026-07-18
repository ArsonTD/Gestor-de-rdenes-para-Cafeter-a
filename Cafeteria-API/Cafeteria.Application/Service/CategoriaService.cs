using Cafeteria.Application.Contract;
using Cafeteria.Application.Core;
using Cafeteria.Application.Dtos.Categoria;
using Cafeteria.Infrastructure.Interfaces;
using CategoriaEntity = Cafeteria.Domain.Entities.Categoria;

namespace Cafeteria.Application.Service
{
    /// <summary>
    /// Servicio de negocio de categorías. Valida, mapea DTO ↔ entidad y delega la
    /// persistencia en el repositorio.
    /// </summary>
    public class CategoriaService : BaseService, ICategoriaService
    {
        private readonly ICategoriaRepository _categoriaRepository;

        public CategoriaService(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        public Task<ServiceResult> GetAll() => ExecuteAsync(async () =>
        {
            var categorias = await _categoriaRepository.GetAllAsync();
            return ServiceResult.Ok(categorias.Select(Map).ToList());
        });

        public Task<ServiceResult> GetById(int id) => ExecuteAsync(async () =>
        {
            var categoria = await _categoriaRepository.GetByIdAsync(id);
            if (categoria is null)
                return ServiceResult.NotFound($"No existe una categoría con Id {id}.");

            return ServiceResult.Ok(Map(categoria));
        });

        public Task<ServiceResult> Save(CategoriaSaveDto dto) => ExecuteAsync(async () =>
        {
            var error = ValidarNombre(dto.Nombre);
            if (error is not null)
                return ServiceResult.Fail(error);

            var categoria = new CategoriaEntity { Nombre = dto.Nombre.Trim() };
            await _categoriaRepository.AddAsync(categoria);

            return ServiceResult.Ok(Map(categoria), "Categoría creada correctamente.");
        });

        public Task<ServiceResult> Update(int id, CategoriaUpdateDto dto) => ExecuteAsync(async () =>
        {
            var error = ValidarNombre(dto.Nombre);
            if (error is not null)
                return ServiceResult.Fail(error);

            var categoria = await _categoriaRepository.GetByIdAsync(id);
            if (categoria is null)
                return ServiceResult.NotFound($"No existe una categoría con Id {id}.");

            categoria.Nombre = dto.Nombre.Trim();
            await _categoriaRepository.UpdateAsync(categoria);

            return ServiceResult.Ok(Map(categoria), "Categoría actualizada correctamente.");
        });

        public Task<ServiceResult> Remove(int id) => ExecuteAsync(async () =>
        {
            if (!await _categoriaRepository.ExistsAsync(id))
                return ServiceResult.NotFound($"No existe una categoría con Id {id}.");

            await _categoriaRepository.DeleteAsync(id);
            return ServiceResult.Ok(message: "Categoría eliminada correctamente.");
        });

        // -------- Validaciones de campo --------
        private static string? ValidarNombre(string? nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return "El nombre de la categoría es obligatorio.";

            var limpio = nombre.Trim();
            if (limpio.Length < 2)
                return "El nombre debe tener al menos 2 caracteres.";
            if (limpio.Length > 100)
                return "El nombre no puede superar los 100 caracteres.";

            return null;
        }

        // -------- Mapeo entidad -> DTO --------
        private static CategoriaGetDto Map(CategoriaEntity c) => new()
        {
            Id = c.Id,
            Nombre = c.Nombre
        };
    }
}
