using Application.Interfaces.Repositories;
using Application.Interfaces.Repositories.BattleshipMatch.Read;
using Application.Interfaces.Services;
using Application.Services;
using Infrastructure.Data;
using Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Repositories;
using System.Runtime.CompilerServices;

namespace Infrastructure.Identity
{
    public static class ServicesResgistration
    {
        public static void AddPersistenceLayerIocForWenApp(this IServiceCollection services, IConfiguration config)
        {
            GeneralConfiguration(services, config);

            #region Persistence
            // Solicitud de FriendRequest
            services.AddScoped<IFriendRequestReadRepository, FriendRequestRepository>();
            services.AddScoped<IFriendRequestWriteRepository, FriendRequestRepository>();

            // Solicitud de Friendship (Asegúrate de que FriendshipRepository implemente estas interfaces)
            services.AddScoped<IFriendReadRepository, FriendRepository>();
            services.AddScoped<IFriendWriteRepository, FriendRepository>();

            services.AddScoped<IPostReadRepository, PostRepository>();
            services.AddScoped<IPostWriteRepository, PostRepository>();

            services.AddScoped<ICommentWriteRepository, CommentRepository>();
            services.AddScoped<ICommentReadRepository, CommentRepository>();

            services.AddScoped<IReactionReadRepository, ReactionRepository>();
            services.AddScoped<IReactionWriteRepository, ReactionRepository>();

            //Repositorios de Battleship
            services.AddScoped<IBattleshipMatchReadRepository, BattleshipMatchRepository>();
            services.AddScoped<IBattleshipMatchWriteRepository, BattleshipMatchRepository>();
            services.AddScoped<IShipReadRepository, ShipRepository>();
            services.AddScoped<IShipWriteRepository, ShipRepository>();
            services.AddScoped<IAttackReadRepository, AttackRepository>();
            services.AddScoped<IAttackWriteRepository, AttackRepository>();

            //Notificaciones
            services.AddScoped<INotificationReadRepository, NotificationRepository>();
            services.AddScoped<INotificationWriteRepository, NotificationRepository>();
            #endregion
        }

        private static void GeneralConfiguration(IServiceCollection services, IConfiguration config)
        {
            #region
            if (config.GetValue<bool>("UseMemoryDatabase"))
            {
                services.AddDbContext<ApplicationDBContext>(opt =>
                                    opt.UseInMemoryDatabase("AppDb"));
            }
            else
            {
                var connectionString = config.GetConnectionString("DefaultConnection");
                services.AddDbContext<ApplicationDBContext>(

                    (ServiceProvider, opt) =>
                    {
                        opt.EnableSensitiveDataLogging();
                        opt.UseSqlServer(connectionString,
                            mbox => mbox.MigrationsAssembly(typeof(ApplicationDBContext).Assembly.FullName));
                    },
                    contextLifetime: ServiceLifetime.Scoped,
                    optionsLifetime: ServiceLifetime.Scoped

                );

            }
            #endregion
        }
    }
}