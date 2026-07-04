using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Data.EntityConfiguratios
{
    public class ReactionConfiguration : IEntityTypeConfiguration<Reaction>
    {
        public void Configure(EntityTypeBuilder<Reaction> builder)
        {
            builder.HasKey(r => r.Id);

            // Regla de Negocio: Un usuario solo puede reaccionar UNA vez a un mismo post
            builder.HasIndex(r => new { r.PostId, r.UserId }).IsUnique();
        }
    }
}
