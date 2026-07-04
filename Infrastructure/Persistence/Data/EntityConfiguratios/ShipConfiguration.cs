using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Data.EntityConfiguratios
{
    public class ShipConfiguration : IEntityTypeConfiguration<Ship>
    {
        public void Configure(EntityTypeBuilder<Ship> builder)
        {
            builder.HasKey(s => s.Id);

            // Índice para buscar rápidamente los barcos de un jugador en una partida
            builder.HasIndex(s => new { s.MatchId, s.PlayerId });
        }
    }
}
