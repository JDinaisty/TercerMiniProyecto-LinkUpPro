using Application.Interfaces.Generics;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Repositories
{
    public interface IAttackReadRepository : IGenericReadRepository<Attack>
    {
        /// <summary>
        /// Verifica si un jugador ya atacó una coordenada específica en el tablero.
        /// </summary>
        Task<bool> HasAttackedCoordinateAsync(Guid matchId, string attackerId, int x, int y);
    }
}
