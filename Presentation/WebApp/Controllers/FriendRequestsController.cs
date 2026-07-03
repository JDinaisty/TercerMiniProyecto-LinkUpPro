using Application.Interfaces.Services;
using Application.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs;
using System.Security.Claims;
using System.Threading.Tasks;

namespace WebApp.Controllers
{
    [Authorize] // 🔒 SEGURIDAD: Toda la gestión de solicitudes debe estar protegida
    public class FriendRequestsController : Controller
    {
        public readonly IFriendRequestService _friendRequestService;

        public FriendRequestsController(IFriendRequestService friendRequestService)
        {
            _friendRequestService = friendRequestService;
        }

        // 🔒 SEGURIDAD: Eliminamos 'currentUser' como parámetro de TODAS las acciones.
        // Esto previene manipulación de URLs donde el usuario A intenta ver/modificar solicitudes del usuario B.
        public async Task<IActionResult> Index()
        {
            var currentUser = User.FindFirstValue(ClaimTypes.NameIdentifier);

            RequestsIndexVM requests = new RequestsIndexVM();
            requests.ReceivedRequests = await _friendRequestService.GetPendingAsync(currentUser);
            requests.SentRequests = await _friendRequestService.GetSentAsync(currentUser);
            requests.PendingCount = await _friendRequestService.GetPendingCountAsync(currentUser);

            return View(requests);
        }

        [HttpGet]
        public async Task<IActionResult> Create(string? userName = null)
        {
            var currentUser = User.FindFirstValue(ClaimTypes.NameIdentifier);

            IEnumerable<EligibleUserVM> lista;
            if (!string.IsNullOrEmpty(userName))
            {
                lista = await _friendRequestService.GetEligibleUsersForRequestAsync(Guid.Parse(currentUser), userName);
            }
            else
            {
                lista = await _friendRequestService.GetEligibleUsersForRequestAsync(Guid.Parse(currentUser));
            }

            return View(lista);
        }

        [HttpPost]
        [ValidateAntiForgeryToken] // 🔒 SEGURIDAD: Agregada protección CSRF faltante
        public async Task<IActionResult> SendRequest(string ReceiverId)
        {
            var currentUser = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var sendFriendRequestDto = new SendFriendRequestDto
            {
                SenderId = Guid.Parse(currentUser),
                ReceiverId = Guid.Parse(ReceiverId)
            };

            var result = await _friendRequestService.SendRequestAsync(sendFriendRequestDto);

            if (result.HasError)
            {
                TempData["RequestError"] = result.Error ?? "No se pudo enviar la solicitud.";
                return RedirectToAction("Create");
            }

            TempData["RequestSuccess"] = "¡Solicitud de amistad enviada con éxito!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(string RequestId)
        {
            var currentUser = User.FindFirstValue(ClaimTypes.NameIdentifier);
            try
            {
                await _friendRequestService.CancelRequestAsync(Guid.Parse(RequestId), currentUser);
                TempData["SuccessMessage"] = "La solicitud de amistad fue cancelada con éxito.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"No se pudo cancelar la solicitud: {ex.Message}";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HideFromHistory(string RequestId)
        {
            var currentUser = User.FindFirstValue(ClaimTypes.NameIdentifier);
            try
            {
                await _friendRequestService.HideFromHistoryAsync(Guid.Parse(RequestId), currentUser);
                TempData["SuccessMessage"] = "La solicitud de amistad fue eliminada de su historial.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"No se pudo eliminar la solicitud: {ex.Message}";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Accept(string RequestId)
        {
            var currentUser = User.FindFirstValue(ClaimTypes.NameIdentifier);
            try
            {
                await _friendRequestService.AcceptRequestAsync(Guid.Parse(RequestId), Guid.Parse(currentUser));
                TempData["SuccessMessage"] = "La solicitud de amistad fue aceptada con éxito.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"No se pudo aceptar la solicitud: {ex.Message}";
            }
            return RedirectToAction("Index");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(string RequestId)
        {
            var currentUser = User.FindFirstValue(ClaimTypes.NameIdentifier);
            try
            {
                await _friendRequestService.RejectRequestAsync(Guid.Parse(RequestId), currentUser);
                TempData["SuccessMessage"] = "La solicitud de amistad fue rechazada con éxito.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"No se pudo rechazar la solicitud: {ex.Message}";
            }
            return RedirectToAction("Index");
        }
    }
}