using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Data.EntityConfiguratios
{
    public class AttackConfiguration : IEntityTypeConfiguration<Attack>
    {
        public void Configure(EntityTypeBuilder<Attack> builder)
        {
            builder.HasKey(a => a.Id);

            // Regla de Negocio: Un jugador no puede atacar la misma coordenada dos veces en la misma partida
            builder.HasIndex(a => new { a.MatchId, a.AttakerId, a.X, a.Y }).IsUnique();
        }
    }
}
