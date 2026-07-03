using Application.Interfaces.Services;
using Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Application
{
    public static class ServiceRegistration
    {
        // Esta extensión registra todo lo relacionado a la Lógica de Negocio
        public static IServiceCollection AddApplicationLayer(this IServiceCollection services)
        {
            // Servicios específicos de negocio
            services.AddScoped<IFriendRequestService, FriendRequestService>();
            services.AddScoped<IPostService, PostService>();
            services.AddScoped<IReactionService, ReactionService>();
            services.AddScoped<ICommentService, CommentService>();
            services.AddScoped<IBattleshipService, BattleshipService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<IFriendshipService, FriendshipService>();


            // Aquí puedes añadir AutoMapper, validadores, etc.
            return services;
        }
    }
}