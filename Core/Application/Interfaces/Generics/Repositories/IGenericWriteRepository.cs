using System.Linq.Expressions;
using Domain.Entities;

namespace Application.Interfaces.Generics;

/// <summary>
/// Interfaz de escritura para los repositorios
/// </summary>
/// <typeparam name="Entity">Entidad generica que implementa BaseEntity</typeparam>
public interface IGenericWriteRepository<Entity> where Entity : BaseEntity 
{
    /// <summary>
    /// Metodo generico para crear entidades que heredan de BaseEntity
    /// </summary>
    /// <param name="entity">Entidad a crear</param>
    Task CreateAsync(Entity entity);
    /// <summary>
    /// Metodo generico para actualizar entitades que heredan de BaseEntity
    /// </summary>
    /// <param name="entity">Entidad a actualizar</param>
    /// El siguiente fragmento muestra cómo llamar al método y capturar su resultado:
    /// <example>
    /// Esto es un ejemplo
    /// <code>
    /// Update(dto.id, (Entity entity) => 
    ///         {
    ///             entity.Name = dto.Name;
    ///         });
    /// //En el repositorio
    /// var entityToChange = await GetById(id);
    /// UpdateAction(entityToChange);
    /// _context.Update(ChangeEntity);
    /// </code>
    /// </example>
    Task UpdateAsync(Guid id, Action<Entity> UpdateAction);
    
}
