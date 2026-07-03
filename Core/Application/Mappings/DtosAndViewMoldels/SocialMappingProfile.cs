using Application.ViewModels;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using Domain.ValueObjects;
using Shared.DTOs;
using System;

namespace Application.Mappings
{
    public class SocialMappingProfile : Profile
    {
        public SocialMappingProfile()
        {

            //Post
            CreateMap<Post, PostReadDto>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.YoutubeVideoUrl, opt => opt.MapFrom(src => src.Type == ContentType.YoutubeVideo ? src.ContentUrl : null))
                .ForMember(dest => dest.ImagePath, opt => opt.MapFrom(src => src.Type == ContentType.Img ? src.ContentUrl : null));

            CreateMap<PostReadDto, PostViewModel>()
                .ForMember(dest => dest.AuthorId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.Content, opt => opt.MapFrom(src => src.Content))
                .ForMember(dest => dest.MediaUrl, opt => opt.MapFrom(src =>
                    src.Type == ContentType.YoutubeVideo && !string.IsNullOrEmpty(src.YoutubeVideoUrl)
                        ? YouTubeUrl.Create(src.YoutubeVideoUrl).EmbedUrl
                        : src.ImagePath))
                .ForMember(dest => dest.IsVideoPost, opt => opt.MapFrom(src => src.Type == ContentType.YoutubeVideo))
                .ForMember(dest => dest.DisplayDate, opt => opt.MapFrom(src => src.CreatedAt.ToString("g")));

            
            
            //Comments
            CreateMap<Comment, CommentReadDto>()
                .ForMember(dest => dest.id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.AuthorId, opt => opt.MapFrom(src => src.UserId));

            CreateMap<Comment, CommentViewModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.TimeAgo, opt => opt.MapFrom(src => CalculateTimeAgo(src.CreatedAt)));


            // Notificaciones
            CreateMap<NotificationReadDto, NotificationVM>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.id))
                .ForMember(dest => dest.TimeAgo, opt => opt.MapFrom(src => CalculateTimeAgo(src.CreatedAt)))
                .ForMember(dest => dest.IconClass, opt => opt.MapFrom(src => GetIconClass(src.Type)))
                .ForMember(dest => dest.BadgeColorClass, opt => opt.MapFrom(src => GetBadgeColorClass(src.Type)));

        }

        // Helper para mostrar "Hace X minutos/horas"
        private static string CalculateTimeAgo(DateTime date)
        {
            var span = DateTime.UtcNow - date;
            if (span.Days > 30) return date.ToString("dd MMM yyyy");
            if (span.Days > 0) return $"Hace {span.Days} días";
            if (span.Hours > 0) return $"Hace {span.Hours} horas";
            if (span.Minutes > 0) return $"Hace {span.Minutes} min";
            return "Hace un momento";
        }

        private static string GetIconClass(NotificationType type)
        {
            return type switch
            {
                NotificationType.Reaction => "bi-heart-fill",
                NotificationType.Comment => "bi-chat-left-text-fill",
                NotificationType.Reply => "bi-reply-all-fill",
                NotificationType.ReactionChange => "bi-arrow-left-right",
                _ => "bi-bell-fill"
            };
        }

        private static string GetBadgeColorClass(NotificationType type)
        {
            return type switch
            {
                NotificationType.Reaction => "bg-danger",
                NotificationType.Comment => "bg-info",
                NotificationType.Reply => "bg-primary",
                NotificationType.ReactionChange => "bg-warning",
                _ => "bg-secondary"
            };
        }

    }
}
