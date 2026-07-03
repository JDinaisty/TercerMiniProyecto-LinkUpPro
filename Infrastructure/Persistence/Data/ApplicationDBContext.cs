using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Infrastructure.Data
{
    public class ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : DbContext(options)
    {
        #region Tables
        // Módulo: Red Social
        public DbSet<Post> Posts { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Reaction> Reactions { get; set; }

        // Módulo: Social (Amigos y Notificaciones)
        public DbSet<Friendship> Friendships { get; set; }
        public DbSet<FriendRequest> FriendRequests { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        // Módulo: Battleship (Juego)
        public DbSet<Match> Matches { get; set; }
        public DbSet<Ship> Ships { get; set; }
        public DbSet<Attack> Attacks { get; set; }
        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Siempre es buena práctica llamar al método base primero
            base.OnModelCreating(modelBuilder);

            // Esto aplicará automáticamente todas las configuraciones que tenemos en el Canvas (EntitiesConfiguration.cs)
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}