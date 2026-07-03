using Shared.Dtos;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    /// <summary>
    /// DTO utilizado durante la Fase 1 del juego para registrar la posición de un barco.
    /// </summary>
    public class PlaceShipWriteDto : WriteDto
    {
        public Guid MatchId { get; set; }

        /// <summary>
        /// Tamaño del barco a posicionar (2, 3, 4 o 5).
        /// </summary>
        public int ShipSize { get; set; }

        // Coordenada inicial en el tablero 12x12
        public int StartX { get; set; }
        public int StartY { get; set; }

        public ShipDirection Direction { get; set; }
    }
}
