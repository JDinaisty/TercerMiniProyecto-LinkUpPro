using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Data.EntityConfiguratios
{
    public class PostConfiguration : IEntityTypeConfiguration<Post>
    {
        public void Configure(EntityTypeBuilder<Post> builder)
        {
            builder.HasKey(p => p.Id);

            // Límite de caracteres para la publicación según requerimientos
            builder.Property(p => p.Content).IsRequired().HasMaxLength(1000);

            // Relación: 1 Post tiene Muchos Comentarios
            builder.HasMany(p => p.Comments)
                   .WithOne()
                   .HasForeignKey(c => c.PostId)
                   .OnDelete(DeleteBehavior.Cascade); // Si se borra el post, se borran sus comentarios

            // Relación: 1 Post tiene Muchas Reacciones
            builder.HasMany(p => p.Reactions)
                   .WithOne()
                   .HasForeignKey(r => r.PostId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}