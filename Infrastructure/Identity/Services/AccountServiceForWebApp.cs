using Application.Interfaces.Services;
using Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using System.Text;
using Identity.Interfaces;
using Domain.ValueObjects;
using Application.DTOs.User;
using Application.DTOs;

namespace Identity.Services
{

    public class AccountServiceForWebApp : IAccountServiceForWebApp
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        private readonly IEmailService _emailService;

        public AccountServiceForWebApp(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IEmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
        }

        public async Task<ResponseDto> AutenticateAsync(LoginDto loginDto)
        {
            ResponseDto responseDto = new() {HasError = false };

            var user = await _userManager.FindByNameAsync(loginDto.UserName);
            if (user == null)
            {
                responseDto.HasError = true;
                responseDto.Error = $"El nombre de usuario o la contraseña son incorrectos.";
                return responseDto;
            }
            if (!user.EmailConfirmed)
            {
                responseDto.HasError = true;
                responseDto.Error = $"Su cuenta se encuentra inactiva. Debe activarla mediante el enlace enviado a su correo electrónico.";
                return responseDto;
            }

            var result = await _signInManager.PasswordSignInAsync(user.UserName ?? "", loginDto.Password, loginDto.keepSecionActive, true);
            if (result.IsLockedOut)
            {
                responseDto.HasError = true;
                responseDto.Error = "La cuenta se encuentra bloqueada temporalmente debido a varios intentos fallidos. Inténtelo nuevamente en 15 minutos o restablezca su contraseña.";
                return responseDto;
            }
            if (!result.Succeeded)
            {
                responseDto.HasError = true;
                responseDto.Error = $"El nombre de usuario o la contraseña son incorrectos.";
                return responseDto;
            }

            return responseDto;
        }

        public async Task SingOutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<ResponseDto> RegisterUserAsync(SaveUserDto saveDto, string origin)
        {
            ResponseDto responseDto = new() {HasError = false };

            var userName = await _userManager.FindByNameAsync(saveDto.UserName);
            if (userName != null)
            {
                responseDto.HasError = true;
                responseDto.Error = $"Nombre de usuario no valido, seleccione otro";
                return responseDto;
            }
            var userEmail = await _userManager.FindByEmailAsync(saveDto.Email);
            if (userEmail != null)
            {
                responseDto.HasError = true;
                responseDto.Error = $"Usted ya posee una cuenta";
                return responseDto;
            }

            var Phone = PhoneNumber.Create(saveDto.Phone);

            if (!String.IsNullOrWhiteSpace(Phone.Error))
            {
                responseDto.HasError = true;
                responseDto.Error = Phone.Error;
                return responseDto;
            }

            ApplicationUser user = new ApplicationUser()
            {
                Name = saveDto.Name,
                UserName = saveDto.UserName,
                LastName = saveDto.LastName,
                Email = saveDto.Email,
                PhoneNumber = Phone.ToString(),
                ProfilePicturePath = saveDto.ProfilePicturePath,
                EmailConfirmed = false,
                IsActiveAccount = false
            };

            var result = await _userManager.CreateAsync(user, saveDto.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, saveDto.Role);
                string verificationUri = await GetVerificationEmailUriAsync(user, origin);
                await _emailService.SendAsync(new EmailRequestDto()
                {
                    To = saveDto.Email,
                    Subject = "Email varification",
                    HtmlBody = _emailService.HtmlBodyCreateDefault(user.UserName, verificationUri)
                });

                return responseDto;
            }
            else
            {
                responseDto.HasError = true;
                responseDto.Error = $"Ocurrio un error el registrar el usuario, aegurese de registrar coorrectamente todos los datos y colocar una contraseña correcta con Mayusculas, minusculas, numeros y caracteres especiales";
                return responseDto;
            }

        }

        public async Task<ResponseDto> UpdateUserAsync(UpdateUserDto saveDto, string origin)
        {
            ResponseDto responseDto = new() {HasError = false };

            var user = await _userManager.FindByIdAsync(saveDto.Id.ToString());
            if (user == null)
            {
                responseDto.HasError = true;
                responseDto.Error = $"Esta ceunta no existe";
                return responseDto;
            }

            if (user == null)
            {
                responseDto.HasError = true;
                responseDto.Error = $"El usuario no esta registrado";
                return responseDto;
            }

            var Phone = PhoneNumber.Create(saveDto.Phone);

            if (!String.IsNullOrWhiteSpace(Phone.Error))
            {
                responseDto.HasError = true;
                responseDto.Error = Phone.Error;
                return responseDto;
            }

            user.Name = saveDto.Name;
            user.LastName = saveDto.LastName;
            user.PhoneNumber = Phone.ToString();
            user.ProfilePicturePath = string.IsNullOrWhiteSpace(saveDto.ProfilePicturePath) ? user.ProfilePicturePath : saveDto.ProfilePicturePath;
            user.IsActiveAccount = true;


            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {

                return responseDto;
            }
            else
            {
                responseDto.HasError = true;
                responseDto.Error = $"Ocurrio un error al editar el usuario";
                return responseDto;
            }

        }


        public async Task<ResponseDto> ConfrimAccountAsync(string userId, string token)
        {
            ResponseDto responseDto = new() {HasError = false};

            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                responseDto.Error = "Error al autenticar, usuario ya auntenticado o inexistente";
                responseDto.HasError = true;
                return responseDto;
            }

            token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));
            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (result.Succeeded)
            {
                user.IsActiveAccount = true;
                result = await _userManager.UpdateAsync(user);
                if (!result.Succeeded) 
                {
                    responseDto.Error = $"Error al activar la cuenta";
                    responseDto.HasError = true;
                    return responseDto; 
                }
                responseDto.Error = $"Cuenta confimada: Bienvenido {user.UserName}";
                responseDto.HasError = false;
                return responseDto;
            }
            else
            {
                responseDto.Error ="Ocurrio un error al confirmar";
                responseDto.HasError = true;
                return responseDto;
            }
        }

        public async Task<ResponseDto> DeleteAsync(Guid id)
        {
            ResponseDto responseDto = new() { HasError = false };
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                responseDto.HasError = true;
                responseDto.Error = $"Esta cauneta no esta registrada";
                return responseDto;
            }

            await _userManager.DeleteAsync(user);
            return responseDto;
        }

        public async Task<ResponseDto> DesactivateAsync(Guid id)
        {
            ResponseDto responseDto = new() { HasError = false };
            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
            {
                responseDto.HasError = true;
                responseDto.Error = $"Esta cauneta no esta registrada";
                return responseDto;
            }

            user.IsActiveAccount = false;
            await _userManager.UpdateAsync(user);
            return responseDto;
        }

        public async Task<List<UserDto>> GetAllAsync(bool? isActiveAccount = true)
        {
            // 1. Traemos los usuarios filtrados desde la base de datos a memoria
            var query = _userManager.Users.AsQueryable();

            if (isActiveAccount.HasValue)
            {
                query = query.Where(u => u.IsActiveAccount == isActiveAccount.Value);
            }

            var usersFromDb = await query.ToListAsync();

            // 2. Mapeamos en memoria (aquí sí funcionan Guid.Parse y lógica de C#)
            var userDtos = new List<UserDto>();

            foreach (var s in usersFromDb)
            {
                // Buscamos los roles asignados a este usuario desde el manager
                var roles = await _userManager.GetRolesAsync(s);

                userDtos.Add(new UserDto
                {
                    Id = Guid.Parse(s.Id),
                    Name = s.Name, // Identity usa UserName por defecto, o tu propiedad 'Name' si la agregaste
                    LastName = s.LastName,
                    UserName = s.UserName,
                    Email = s.Email,
                    IsEmailConfirmed = s.EmailConfirmed,
                    Phone = s.PhoneNumber,
                    ProfilePicturePath = s.ProfilePicturePath,
                    IsActiveAccount = s.IsActiveAccount,
                    Role = roles.FirstOrDefault() ?? "Sin Rol" // Asigna el primer rol que encuentre
                });
            }

            return userDtos;
        }

        public async Task<UserDto> GetByIdAsync(Guid id)
        {
            // 1. Buscamos el usuario directamente por su ID en la base de datos
            var userFromDb = await _userManager.FindByIdAsync(id.ToString());

            // Si no existe, puedes retornar null (y manejarlo en el controlador con un NotFound)
            if (userFromDb == null)
            {
                return null;
            }

            // 2. Buscamos los roles asignados a este usuario específico
            var roles = await _userManager.GetRolesAsync(userFromDb);

            // 3. Mapeamos y retornamos el DTO
            return new UserDto
            {
                Id = Guid.Parse(userFromDb.Id),
                Name = userFromDb.Name,
                LastName = userFromDb.LastName,
                UserName = userFromDb.UserName,
                Email = userFromDb.Email,
                IsEmailConfirmed = userFromDb.EmailConfirmed,
                Phone = userFromDb.PhoneNumber,
                ProfilePicturePath = userFromDb.ProfilePicturePath,
                IsActiveAccount = userFromDb.IsActiveAccount,
                Role = roles.FirstOrDefault() ?? "Sin Rol"
            };
        }


        public async Task<ResponseDto> ForgotPasswordAsync(ForgotPasswordRequestDto requestDto)
        {
            ResponseDto responseDto = new() { HasError = false };
            var user = await _userManager.FindByNameAsync(requestDto.UserName);
            if (user == null)
            {
                responseDto.HasError = true;
                responseDto.Error = $"Esta cauneta no esta registrada";
                return responseDto;
            }

            string resetUri = await GetResetPasswordUriAsync(user, requestDto.origin);

            await _emailService.SendAsync(new EmailRequestDto()
            {
                To = user.Email,
                HtmlBody = _emailService.HtmlBodyResetDefault(user.UserName, resetUri),
                Subject = "Reset Password"
            });

            return responseDto;
        }

        public async Task<ResponseDto> ResetPasswordAsync(ResetPasswordRequestDto requestDto)
        {
            ResponseDto responseDto = new() { HasError = false };
            var user = await _userManager.FindByIdAsync(requestDto.UserId);
            if (user == null)
            {
                responseDto.HasError = true;
                responseDto.Error = $"Esta cauneta no esta registrada";
                return responseDto;
            }

            var token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(requestDto.token));
            var result = await _userManager.ResetPasswordAsync(user, token, requestDto.NewPassword);
            if (!result.Succeeded)
            {
                responseDto.HasError = true;
                responseDto.Error = $"Ocurrio un error con el cambio de contraseña";
                return responseDto;
            }

            user.EmailConfirmed = true;
            await _userManager.UpdateAsync(user);

            return responseDto;
        }

        public async Task ResendActivationEmailAsync(string userName, string origin)
        {
            // 1. Buscar el usuario por su UserName
            ApplicationUser user = await _userManager.FindByNameAsync(userName);

            // Regla de Seguridad contra enumeración de usuarios: 
            // Si el usuario no existe, salimos silenciosamente para no revelar si el username existe en el sistema.
            if (user == null)
            {
                return;
            }

            // Si la cuenta ya está confirmada, no hace falta reenviar nada
            if (user.EmailConfirmed)
            {
                return;
            }

            // 2. Generar la URI de verificación usando await
            string verificationUri = await GetVerificationEmailUriAsync(user, origin);

            // 3. Estructurar el DTO de envío mapeando correctamente las propiedades del objeto 'user'
            var emailRequest = new EmailRequestDto()
            {
                To = user.Email,
                Subject = "Email verification",
                HtmlBody = _emailService.HtmlBodyCreateDefault(user.UserName, verificationUri)
            };

            // 4. Enviar el correo electrónico
            await _emailService.SendAsync(emailRequest);
        }

        public async Task<ResponseDto> ChangePasswordAsync(ChangePasswordDto dto)
        {
            ResponseDto response = new() { HasError = false };
            if(dto == null || string.IsNullOrWhiteSpace(dto.OldPassword) || string.IsNullOrWhiteSpace(dto.NewPassword))
            {
                response.HasError = true;
                response.Error = $"Envie todos los valores";
                return response;
            }

            var user = await _userManager.FindByNameAsync(dto.UserName);

            if (user != null)
            {
                var result = await _userManager.ChangePasswordAsync(user, dto.OldPassword, dto.NewPassword);

                if (result.Succeeded)
                {
                    return response;
                }
                else
                {
                    response.HasError = true;
                    response.Error = $"Asegure de rellenear todos los campos correctamente";
                    return response;
                }
            }
            else
            {
                response.HasError = true;
                response.Error = $"El usuario no existe";
                return response;
            }
        }

        #region Private Methods
        private async Task<string> GetVerificationEmailUriAsync(ApplicationUser user, string origin)
        {
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            token = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            var route = "Account/ActivateAccount";
            var completeUrl = new Uri(string.Concat($"{origin}/", route));

            var verificationUri = QueryHelpers.AddQueryString(completeUrl.ToString(), "userId", user.Id);
            verificationUri = QueryHelpers.AddQueryString(verificationUri, "token", token);

            return verificationUri;
        }

        private async Task<string> GetResetPasswordUriAsync(ApplicationUser user, string origin)
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            token = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            var route = "Account/ResetPassword";
            var completeUrl = new Uri(string.Concat($"{origin}/", route));

            var resetUri = QueryHelpers.AddQueryString(completeUrl.ToString(), "userId", user.Id);


            resetUri = QueryHelpers.AddQueryString(resetUri, "token", token);

            return resetUri;
        }
    }

        #endregion
}

