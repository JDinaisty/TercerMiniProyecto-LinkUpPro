using Application.DTOs.User;
using Application.Interfaces.Services;
using Application.ViewModels;
using Application.ViewModels.AuthVMs;
using AutoMapper;
using Domain.Enums;
using Identity.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace WebApp.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IAccountServiceForWebApp _accountService;
        private readonly IAlmacenamientoService _almacenamientoService;
        private readonly IFriendshipService _friendshipService;
        private readonly IPostService _postService;
        private readonly ICommentService _commentService;
        private readonly IMapper _mapper;

        public ProfileController(
            IAccountServiceForWebApp accountService,
            IMapper mapper,
            IAlmacenamientoService almacenamientoService,
            IFriendshipService friendshipService,
            IPostService postService,
            ICommentService commentService)
        {
            _accountService = accountService;
            _almacenamientoService = almacenamientoService;
            _mapper = mapper;
            _friendshipService = friendshipService;
            _postService = postService;
            _commentService = commentService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var currentId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentId))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _accountService.GetByIdAsync(Guid.Parse(currentId));

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            UserProfileVM profile = _mapper.Map<UserProfileVM>(user);
            return View(profile);
        }

        // 🔒 Perfil de un Amigo (Solo Lectura con Publicaciones)
        [HttpGet]
        public async Task<IActionResult> Friend(string? userId, string? username)
        {
            var currentId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentId)) return RedirectToAction("Login", "Account");

            UserDto targetUser = null;

            // Intentar obtener el usuario por ID o por Username
            if (!string.IsNullOrEmpty(userId) && Guid.TryParse(userId, out Guid parsedId))
            {
                targetUser = await _accountService.GetByIdAsync(parsedId);
            }
            else if (!string.IsNullOrEmpty(username))
            {
                var allUsers = await _accountService.GetAllAsync(true);
                targetUser = allUsers.FirstOrDefault(u => u.UserName.Equals(username, StringComparison.OrdinalIgnoreCase));
            }

            // 1. Validar que el usuario exista y esté activo
            if (targetUser == null || !targetUser.IsActiveAccount)
            {
                TempData["ErrorMessage"] = "El usuario no existe o se encuentra inactivo.";
                return RedirectToAction("Index", "Home");
            }

            // 2. Si el usuario intenta ver su propio perfil desde un link externo, redirigirlo a su configuración
            if (targetUser.Id.ToString() == currentId)
            {
                return RedirectToAction(nameof(Index));
            }

            // 3. 🔒 SEGURIDAD RÚBRICA: Validar que EXISTA una amistad activa
            var activeFriends = await _friendshipService.GetActiveFriendsAsync(currentId);
            bool isFriend = activeFriends != null && activeFriends.Any(f => f.id == targetUser.Id);

            if (!isFriend)
            {
                TempData["ErrorMessage"] = "No posee permisos para visualizar el perfil de este usuario.";
                return RedirectToAction("Index", "Home");
            }

            // 4. Calcular Amigos en Común
            int commonFriendsCount = 0;
            var targetFriends = await _friendshipService.GetActiveFriendsAsync(targetUser.Id.ToString());

            if (activeFriends != null && targetFriends != null)
            {
                var myFriendIds = activeFriends.Select(f => f.id).ToList();
                commonFriendsCount = targetFriends.Count(f => myFriendIds.Contains(f.id));
            }

            // 5. Cargar las publicaciones del amigo (Solo amigos y activas)
            var feedDtos = await _postService.GetFeedAsync(currentId);
            var friendPosts = feedDtos
                .Where(p => p.UserId == targetUser.Id && p.Privacy == PrivacyLevel.FriendsOnly)
                .ToList();

            var feedViewModels = _mapper.Map<List<PostViewModel>>(friendPosts);

            // Inyectar el usuario actual y cargar comentarios para que el partial '_PostCard' funcione
            foreach (var post in feedViewModels)
            {
                post.CurrentUserId = currentId;
                post.RecentComments = await _commentService.GetCommentsByPostIdAsync(post.Id);
            }

            // 6. Construir ViewModel y retornar la Vista
            var vm = new FriendProfileVM
            {
                Id = targetUser.Id.ToString(),
                Name = targetUser.Name,
                LastName = targetUser.LastName,
                UserName = targetUser.UserName,
                ProfilePicturePath = targetUser.ProfilePicturePath,
                CommonFriendsCount = commonFriendsCount,
                Posts = feedViewModels
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordVM vm)
        {
            if (vm == null || !ModelState.IsValid)
            {
                TempData["PasswordError"] = "Debe llenar correctamente los apartados de contraseña.";
                return RedirectToAction(nameof(Index));
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _accountService.GetByIdAsync(Guid.Parse(currentUserId));
            vm.UserName = user.UserName;

            var dto = _mapper.Map<ChangePasswordDto>(vm);
            var result = await _accountService.ChangePasswordAsync(dto);

            if (result.HasError)
            {
                TempData["PasswordError"] = result.Error;
                return RedirectToAction(nameof(Index));
            }

            await _accountService.SingOutAsync();
            return RedirectToAction("Login", "Account");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UpdateVM model)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentUserId))
            {
                return RedirectToAction("Login", "Account");
            }

            if (!ModelState.IsValid)
            {
                TempData["ProfileError"] = "Por favor, complete los campos obligatorios con el formato correcto.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                UpdateUserDto dto = _mapper.Map<UpdateUserDto>(model);
                dto.Id = Guid.Parse(currentUserId);
                dto.IsActiveAccount = true;

                var user = await _accountService.GetByIdAsync(Guid.Parse(currentUserId));

                if (model.ProfilePicture != null)
                {
                    string urlFoto = await _almacenamientoService.GuardarArchivoLocalAsync(model.ProfilePicture, user.UserName);
                    dto.ProfilePicturePath = urlFoto;
                }
                else
                {
                    dto.ProfilePicturePath = user.ProfilePicturePath;
                }

                var origin = Request.Headers.Origin.ToString() ?? string.Empty;
                var response = await _accountService.UpdateUserAsync(dto, origin);

                if (response.HasError)
                {
                    TempData["ProfileError"] = response.Error ?? "Ocurrió un error al actualizar los datos.";
                    return RedirectToAction(nameof(Index));
                }

                TempData["ProfileSuccess"] = "Su usuario fue actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ProfileError"] = $"Error crítico de sistema: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}