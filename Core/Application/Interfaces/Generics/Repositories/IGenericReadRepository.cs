using System.Linq.Expressions;
using Domain.Entities;

namespace Application.Interfaces.Generics;

/// <summary>
/// Interfaz de lectura para los repositorios
/// </summary>
/// <typeparam name="Entity">Entidad generica que implementa BaseEntity</typeparam>
public interface IGenericReadRepository<Entity> where Entity : BaseEntity 
{
    ///<summary>
    /// Metodo para retornar varias entidades en conjunto
    ///</summary>
    /// <returns>Una lista de una entidad que implementa BaseEntity,
    /// 		 sin filtrado por una condicion</returns>
    Task<IReadOnlyList<Entity>> GetAllAsync();
    ///<summary>
    /// Metodo para retornar varias entidades en conjunto
    ///</summary>
    /// <param name="condition">Filtro generico de busqueda</param>
    /// <returns>Una lista de una entidad que implementa BaseEntity,
    /// 		filtrada por una condicion</returns>
    Task<IReadOnlyList<Entity>> GetAllAsync(Expression<Func<Entity, bool>> condition);
    /// <summary>
    /// Metodo para encontrar por Id
    /// </summary>
    /// <param name="id">Representa el id de la entidad a buscar</param>
    /// <returns>Entidad que implemetan BaseEntity</returns>
    Task<Entity?> GetByIdAsync(Guid id);
}
