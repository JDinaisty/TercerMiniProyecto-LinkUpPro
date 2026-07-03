using Application.Interfaces.Generics;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Repositories
{
    public interface IReactionWriteRepository : IGenericWriteRepository<Reaction>
    {
        /// <summary>
        /// Borrado físico de la reacción cuando el usuario decide quitar el "Me gusta".
        /// </summary>
        Task HardDeleteAsync(Reaction reaction);
    }
}
