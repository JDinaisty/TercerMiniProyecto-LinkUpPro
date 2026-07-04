using Application.Dtos;

namespace Application.Interfaces.Generics;
/// <summary>
/// Interfaz de lectura para los servicios
/// </summary>
/// <typeparam name="RDto">DTO que implementa ReadDto</typeparam>
public interface IGenericReadService<RDto> where RDto : ReadDto
{
    /// <summary>
    /// Metodo para retornar una lista del DTO que implementa ReadDto
    /// </summary>
    /// <returns>Un IEnumerable del DTO que implementa ReadDto</returns>
    Task<IReadOnlyList<RDto>> GetAllAsync();
    /// <summary>
    /// Metodo para encontrar por Id
    /// </summary>
    /// <param name="id">Representa el id del DTO a buscar</param>
    /// <returns>DTO que implementa ReadDto</returns>
    Task<RDto> GetByIdAsync(Guid id);
}
