using Application.Interfaces.Generics;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IShipReadRepository : IGenericReadRepository<Ship>
    {
        /// <summary>
        /// Obtiene todos los barcos posicionados por un jugador en una partida específica.
        /// </summary>
        Task<IReadOnlyList<Ship>> GetPlayerShipsInMatchAsync(Guid matchId, string playerId);
    }
}
