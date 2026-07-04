using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Data.EntityConfiguratios
{
    public class FriendshipConfiguration : IEntityTypeConfiguration<Friendship>
    {
        public void Configure(EntityTypeBuilder<Friendship> builder)
        {
            builder.HasKey(f => f.Id);

            // Regla de Negocio: Evitar que dos usuarios sean amigos múltiples veces en la BD
            builder.HasIndex(f => new { f.UserId, f.FriendId }).IsUnique();
        }
    }
}
