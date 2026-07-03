using System.Linq.Expressions;
using Domain.Entities;

namespace Application.Interfaces.Generics;

public interface IGenericManyToManyRepository<Entity> /*where Entity : ElectionPer*/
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
    /// Metodo generico para crear entidades que heredan de BaseEntity
    /// </summary>
    /// <param name="entity">Entidad a crear</param>
    Task Create(Entity entity);
}