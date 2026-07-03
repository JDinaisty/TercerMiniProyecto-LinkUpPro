using Application.Interfaces.Generics;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Repositories
{
    public interface IPostWriteRepository : IGenericWriteRepository<Post>
    {
        /// <summary>
        /// Realiza un borrado lógico de la publicación (IsActive = false).
        /// </summary>
        Task LogicalDeleteAsync(Guid postId);
    }
}
