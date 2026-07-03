using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    /// <summary>
    /// DTO utilizado durante la Fase 2 del juego para registrar un intento de ataque.
    /// </summary>
    public class AttackWriteDto : WriteDto
    {
        public Guid MatchId { get; set; }

        // Coordenadas objetivo del ataque en el tablero de 12x12
        public int TargetX { get; set; }
        public int TargetY { get; set; }
    }
}
