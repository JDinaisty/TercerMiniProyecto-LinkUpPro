using Application.DTOs.User;
using Shared.DTOs;
using Shared.DTOs.User;

namespace Identity.Interfaces
{
    public interface IAccountServiceForWebApp
    {
        Task<ResponseDto> AutenticateAsync(LoginDto loginDto);
        Task<ResponseDto> ChangePasswordAsync(ChangePasswordDto dto);
        Task<ResponseDto> ConfrimAccountAsync(string userId, string token);
        Task<ResponseDto> DeleteAsync(Guid id);
        Task<ResponseDto> DesactivateAsync(Guid id);
        Task<ResponseDto> ForgotPasswordAsync(ForgotPasswordRequestDto requestDto);
        Task<List<UserDto>> GetAllAsync(bool? isActiveAccount = true);
        Task<UserDto> GetByIdAsync(Guid id);
        Task<ResponseDto> RegisterUserAsync(SaveUserDto saveDto, string origin);
        Task ResendActivationEmailAsync(string userName, string origin);
        Task<ResponseDto> ResetPasswordAsync(ResetPasswordRequestDto requestDto);
        Task SingOutAsync();
        Task<ResponseDto> UpdateUserAsync(UpdateUserDto saveDto, string origin);
    }
}