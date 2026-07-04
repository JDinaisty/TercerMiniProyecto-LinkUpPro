using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Data.EntityConfiguratios
{
    public class MatchConfiguration : IEntityTypeConfiguration<Match>
    {
        public void Configure(EntityTypeBuilder<Match> builder)
        {
            builder.HasKey(m => m.Id);

            // Índices para búsquedas rápidas en el historial
            builder.HasIndex(m => m.Player1Id);
            builder.HasIndex(m => m.Player2Id);
        }
    }
}
