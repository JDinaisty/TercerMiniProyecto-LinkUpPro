using Application.Interfaces.Generics;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Repositories
{
    public interface IBattleshipMatchReadRepository : IGenericReadRepository<Match>
    {
        /// <summary>
        /// Obtiene todas las partidas activas (en curso o en configuración) de un usuario.
        /// </summary>
        Task<IReadOnlyList<Match>> GetActiveMatchesForUserAsync(string userId);

        /// <summary>
        /// Obtiene el historial de partidas finalizadas de un usuario.
        /// </summary>
        Task<IReadOnlyList<Match>> GetFinishedMatchesForUserAsync(string userId);

        /// <summary>
        /// Verifica si los usuarios ya tienen una partida activa entre ellos.
        /// </summary>
        Task<bool> HasActiveMatchBetweenUsersAsync(string player1Id, string player2Id);
    }
}
