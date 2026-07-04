using Application.Dtos;

namespace Application.Interfaces.Generics;
/// <summary>
/// Interfaz de escritura para los servicios
/// </summary>
/// <typeparam name="WDto">DTO que implementa WriteDto</typeparam>
public interface IGenericWriteService<WDto> where WDto : WriteDto
{
    ///<summary>
    ///Metodo generico para crear entidades
    ///</summary>
    ///<param name="dto">Representa los datos de la entidad a crear</param>
    Task Create(WDto dto);
    ///<summary>
    ///Metodo generico para actualizar entitades
    ///</summary>
    ///<param name="id">Id de la entidad que se quiere cambiar</param>
    ///<param name="dto">Representa los nuevos datos de la entidad</param>
    Task Update(Guid id, WDto dto);
}