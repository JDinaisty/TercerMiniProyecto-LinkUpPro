using Application.DTOs.User;
using Application.ViewModels;
using AutoMapper;

namespace Application.Mappings.DtosAndViewMoldels
{
    public class ChangePasswordMappingProfile : Profile
    {
        public ChangePasswordMappingProfile() 
        {
            CreateMap<ChangePasswordDto, ChangePasswordVM>().ReverseMap();
        }
    }
}
