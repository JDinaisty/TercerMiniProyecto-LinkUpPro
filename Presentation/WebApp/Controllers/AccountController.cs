using Shared.DTOs.User;
using Application.Interfaces.Services;
using Application.Mappings;
using Application.ViewModels;
using AutoMapper; // Descomenta donde tengas tus ViewModels (LoginVM, RegisterVM, etc.)
using Identity.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.ViewModels.AuthVMs;

namespace WebApp.Controllers
{
    /// <summary>
    /// Controlador responsable de la autenticación y gestión de acceso.
    /// Protegido por defecto, se exponen acciones específicas con [AllowAnonymous].
    /// </summary>
    [Authorize]
    public class AccountController : Controller
    {
        // Se inyecta la interfaz del servicio, NO el UserManager directamente (Regla de Arquitectura Onion)
        private readonly IAccountServiceForWebApp _accountService;
        private readonly IAlmacenamientoService _almacenamientoService;
        private readonly IMapper _mapper;
        public AccountController(IAccountServiceForWebApp accountService, IMapper mapper, IAlmacenamientoService almacenamientoService)
        {
            _accountService = accountService;
            _mapper = mapper;
            _almacenamientoService = almacenamientoService;
        }

        #region Login (Inicio de Sesión)

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            // Validar que un usuario autenticado no pueda ver el Login
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken] // Protección obligatoria CSRF
        public async Task<IActionResult> Login(LoginVM model) 
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var modelDto = _mapper.Map<LoginDto>(model);

            var response = await _accountService.AutenticateAsync(modelDto);

            if (response.HasError)
            {
                // Mostramos el error genérico o específico (como cuenta bloqueada)
                ModelState.AddModelError(string.Empty, response.Error);
                return AccessDenied();
            }

            return RedirectToAction("Index", "Home");
        }

        #endregion

        #region Register (Registro)

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterVM model)
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // 1. Mapear RegisterVM a SaveUserDto (AutoMapper se encarga de extraer el Stream)
            SaveUserDto dto = _mapper.Map<SaveUserDto>(model);

            string urlFoto = await _almacenamientoService.GuardarArchivoLocalAsync(model.File, model.UserName);

            dto.ProfilePicturePath = urlFoto;

            var origin = Request.Headers.Origin.ToString() ?? string.Empty;
            // 2. Llamar al servicio de identidad
            var response = await _accountService.RegisterUserAsync(dto, origin);

            if (response.HasError)
            {
                ModelState.AddModelError(string.Empty, response.Error);
                return View(model);
            }

            ViewBag.Message = "Su cuenta fue creada correctamente. Hemos enviado un enlace de activación a su correo electrónico.";
            return View("MessageTemplate");
        }

        #endregion

        #region Activación de Cuenta

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ActivateAccount(string userId, string token)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
            {
                ViewBag.ErrorMessage = "El enlace de activación no es válido o ya fue utilizado.";
                return View("MessageTemplate");
            }

            var result = await _accountService.ConfrimAccountAsync(userId, token);

            if (result.HasError)
            {
                ViewBag.ErrorMessage = "El enlace de activación no es válido o ya fue utilizado.";
                ViewBag.Error = true;
            }
            else
            {
                ViewBag.Message = "Su cuenta fue activada correctamente. Ya puede iniciar sesión.";
                ViewBag.Error = false;
            }

            return View("ActivateAccount");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResendActivation()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResendActivation(string userName) // Usar un ViewModel en la práctica
        {
            if (string.IsNullOrEmpty(userName))
            {
                ModelState.AddModelError(string.Empty, "Debe ingresar su nombre de usuario.");
                return View();
            }

            var origin = Request.Headers.Origin.ToString() ?? string.Empty;

            await _accountService.ResendActivationEmailAsync(userName, origin);
            // Mensaje de seguridad exigido por la rúbrica (No revelar si existe)
            ViewBag.Message = "Si la cuenta existe y todavía no ha sido activada, recibirá un nuevo enlace de activación.";
            return View("ActivateAccount");
        }

        #endregion

        #region Restablecimiento de Contraseña

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(string userName)
        {
            if (string.IsNullOrEmpty(userName))
            {
                ModelState.AddModelError(string.Empty, "Debe ingresar su nombre de usuario.");
                return View();
            }

            var origin = Request.Headers.Origin.ToString() ?? string.Empty;

            ForgotPasswordRequestDto dto = new()
            {
                UserName = userName,
                origin = origin
            };

            var response = await _accountService.ForgotPasswordAsync(dto);

            // Mensaje de seguridad exigido (No revelar si existe)
            ViewBag.Message = "Si el nombre de usuario corresponde a una cuenta registrada, recibirá un enlace para restablecer su contraseña.";
            return View("MessageTemplate");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword(string UserId, string token)
        {
            if (string.IsNullOrEmpty(UserId) || string.IsNullOrEmpty(token))
            {
                ViewBag.ErrorMessage = "El enlace para restablecer la contraseña no es válido.";
                return View("MessageTemplate");
            }

            // Retorna la vista que seleccionaste en el Canvas, el UserId y Token van en los campos ocultos (QueryString)
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }


            var dto = _mapper.Map<ResetPasswordRequestDto>(model);

            var response = await _accountService.ResetPasswordAsync(dto);

            if (!response.HasError)
            {
                ViewBag.Message = "El token no es válido, ya fue utilizado o ha expirado.";
                return View("MessageTemplate");
            }
            

           
            ViewBag.Message = "Su contraseña fue restablecida correctamente. Ya puede iniciar sesión.";
            return View("MessageTemplate");
        }

        #endregion

        #region Logout & Acceso Denegado

        [HttpPost]
        [ValidateAntiForgeryToken] // Obligatorio por requerimiento: El Logout NO puede ser por GET
        public async Task<IActionResult> Logout()
        {
            await _accountService.SingOutAsync();
            return RedirectToAction("Login");
        }

        [HttpGet]
        [AllowAnonymous] // Permitir ver la página de error aunque la sesión caduque
        public IActionResult AccessDenied()
        {
            return View();
        }

        #endregion
    }
}