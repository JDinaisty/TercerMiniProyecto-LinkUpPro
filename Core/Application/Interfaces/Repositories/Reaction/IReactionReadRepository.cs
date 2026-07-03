using Application.Interfaces.Generics;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Repositories
{
    public interface IReactionReadRepository : IGenericReadRepository<Reaction>
    {
        /// <summary>
        /// Verifica si un usuario ya reaccionó a una publicación específica.
        /// </summary>
        Task<Reaction?> GetUserReactionToPostAsync(Guid postId, string userId);
    }
}
