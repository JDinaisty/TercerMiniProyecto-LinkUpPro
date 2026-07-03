using Application.Interfaces.Generics;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Services
{
    public interface IPostService : IGenericReadService<PostReadDto>, IGenericWriteService<PostWriteDto>, IStatusService
    {
        /// <summary>
        /// Obtiene el feed de publicaciones (Las del usuario y las de sus amigos activos que sean SoloAmigos).
        /// </summary>
        /// <param name="userId">Id del usuario autenticado.</param>
        Task<IReadOnlyList<PostReadDto>> GetFeedAsync(string userId);

        /// <summary>
        /// Obtiene las publicaciones creadas exclusivamente por un usuario específico.
        /// </summary>
        /// <param name="userId">Id del usuario a consultar.</param>
        /// <param name="requesterId">Id del usuario que hace la solicitud (para validar privacidad).</param>
        Task<IReadOnlyList<PostReadDto>> GetUserPostsAsync(string userId, string requesterId);
    }
}
