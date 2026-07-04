using Application.DTOs.User;
using Application.ViewModels.AuthVMs;
using AutoMapper;

namespace Application.Mappings.DtosAndViewMoldels
{
    public class ResetPasswordMappingProfile : Profile
    {
        public ResetPasswordMappingProfile()
        {
            CreateMap<ResetPasswordVM, ResetPasswordRequestDto>();
        }
    }
}
