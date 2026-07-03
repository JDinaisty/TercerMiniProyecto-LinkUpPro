using Application.ViewModels.AuthVMs;
using AutoMapper;
using Shared.DTOs.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
