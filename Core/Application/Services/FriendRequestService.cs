using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.ViewModels;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using Identity.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shared.DTOs; // Ajusta según tu namespace real de DTOs

namespace Application.Services
{
    public class FriendRequestService : IFriendRequestService
    {
        private readonly IFriendRequestReadRepository _friendRequestReadRepository;
        private readonly IFriendRequestWriteRepository _friendRequestWriteRepository;
        private readonly IFriendReadRepository _friendshipReadRepository;
        private readonly IFriendWriteRepository _friendshipWriteRepository;
        private readonly IAccountServiceForWebApp _accountServiceForWebApp;
        private readonly IMapper _mapper;

        public FriendRequestService(
            IFriendRequestReadRepository friendRequestReadRepository,
            IFriendRequestWriteRepository friendRequestWriteRepository,
            IFriendReadRepository friendshipReadRepository,
            IFriendWriteRepository friendshipWriteRepository,
            IAccountServiceForWebApp accountServiceForWebApp,
            IMapper mapper)
        {
            _friendRequestReadRepository = friendRequestReadRepository;
            _friendRequestWriteRepository = friendRequestWriteRepository;
            _friendshipReadRepository = friendshipReadRepository;
            _friendshipWriteRepository = friendshipWriteRepository;
            _accountServiceForWebApp = accountServiceForWebApp;
            _mapper = mapper;
        }

        // ==========================================
        // OPERACIONES DEL CICLO DE VIDA DE LA SOLICITUD
        // ==========================================

        public async Task<ResponseDto> SendRequestAsync(SendFriendRequestDto dto)
        {
            var sender = await _accountServiceForWebApp.GetByIdAsync(dto.SenderId);
            var receiver = await _accountServiceForWebApp.GetByIdAsync(dto.ReceiverId);

            if (sender == null || !sender.IsActiveAccount || receiver == null || !receiver.IsActiveAccount)
                throw new InvalidOperationException("No se puede enviar la solicitud porque uno de los usuarios se encuentra inactivo.");

            if (dto.SenderId == dto.ReceiverId)
                throw new InvalidOperationException("No puede enviarse una solicitud a sí mismo.");

            var existingFriendships = await _friendshipReadRepository.GetAllAsync(f =>
                (f.UserId == dto.SenderId && f.FriendId == dto.ReceiverId) ||
                (f.UserId == dto.ReceiverId && f.FriendId == dto.SenderId));

            bool areFriends = existingFriendships.Any(f => f.Status == FriendShipRequestStatus.Accepted);

            if (areFriends)
                throw new InvalidOperationException("Este usuario ya forma parte de su lista de amigos.");

            bool hasPending = await _friendRequestReadRepository.HasPendingRequestBetweenUsersAsync(dto.SenderId.ToString(), dto.ReceiverId.ToString());
            if (hasPending)
                throw new InvalidOperationException("Ya existe una solicitud pendiente entre estos usuarios.");

            var request = new FriendRequest
            {
                Id = Guid.NewGuid(),
                CreatedAt = DateTime.UtcNow,
                SenderId = dto.SenderId,
                ReceverId = dto.ReceiverId,
                Status = FriendShipRequestStatus.Pending,
                IsVisibleForSender = true
            };

            try
            {
                await _friendRequestWriteRepository.CreateAsync(request);

                var response = new ResponseDto{
                    HasError = false
                };

                return response;
            }
            catch(Exception ex)
            {
                var response = new ResponseDto { HasError = true, Error = ex.Message };
                return response;
            }
            
        }

        public async Task AcceptRequestAsync(Guid requestId, Guid receiverId)
        {
            var request = await _friendRequestReadRepository.GetByIdAsync(requestId);

            if (request == null || request.ReceverId != receiverId || request.Status != FriendShipRequestStatus.Pending)
                throw new InvalidOperationException("Esta solicitud ya no se encuentra disponible.");

            var sender = await _accountServiceForWebApp.GetByIdAsync(request.SenderId);
            var receiver = await _accountServiceForWebApp.GetByIdAsync(receiverId);

            if (sender == null || !sender.IsActiveAccount || receiver == null || !receiver.IsActiveAccount)
                throw new InvalidOperationException("No se puede completar la operación.");

            await _friendRequestWriteRepository.UpdateAsync(requestId, req =>
            {
                req.Status = FriendShipRequestStatus.Accepted;
                req.RespondedAt = DateTime.UtcNow;
            });

            var friendships = await _friendshipReadRepository.GetAllAsync(f =>
                (f.UserId == request.SenderId && f.FriendId == request.ReceverId) ||
                (f.UserId == request.ReceverId && f.FriendId == request.SenderId));

            var existingFriendship = friendships.FirstOrDefault();

            if (existingFriendship != null)
            {
                if (existingFriendship.Status != FriendShipRequestStatus.Accepted)
                {
                    await _friendshipWriteRepository.UpdateAsync(existingFriendship.Id, f => f.Status = FriendShipRequestStatus.Accepted);
                }
            }
            else
            {
                await _friendshipWriteRepository.CreateAsync(new Friendship
                {
                    Id = Guid.NewGuid(),
                    CreatedAt = DateTime.UtcNow,
                    UserId = request.SenderId,
                    FriendId = request.ReceverId,
                    Status = FriendShipRequestStatus.Accepted
                });
            }
        }

        public async Task RejectRequestAsync(Guid requestId, string receiverId)
        {
            var request = await _friendRequestReadRepository.GetByIdAsync(requestId);

            if (request == null || request.ReceverId.ToString() != receiverId || request.Status != FriendShipRequestStatus.Pending)
                throw new InvalidOperationException("Esta solicitud ya no se encuentra disponible.");

            await _friendRequestWriteRepository.UpdateAsync(requestId, req =>
            {
                req.Status = FriendShipRequestStatus.Rejected;
                req.RespondedAt = DateTime.UtcNow;
            });
        }

        public async Task CancelRequestAsync(Guid requestId, string senderId)
        {
            var request = await _friendRequestReadRepository.GetByIdAsync(requestId);

            if (request == null || request.SenderId.ToString() != senderId || request.Status != FriendShipRequestStatus.Pending)
                throw new InvalidOperationException("Esta solicitud no se puede cancelar.");

            await _friendRequestWriteRepository.UpdateAsync(requestId, req =>
            {
                req.Status = FriendShipRequestStatus.Cancelled;
                req.CancelldAt = DateTime.UtcNow; // Ajustado a tu error de tipeo (CancelldAt)
            });
        }

        public async Task HideFromHistoryAsync(Guid requestId, string senderId)
        {
            var request = await _friendRequestReadRepository.GetByIdAsync(requestId);

            if (request == null || request.SenderId.ToString() != senderId)
                throw new InvalidOperationException("Solicitud no encontrada o acceso denegado.");

            if (request.Status != FriendShipRequestStatus.Accepted && request.Status != FriendShipRequestStatus.Rejected && request.Status != FriendShipRequestStatus.Cancelled)
                throw new InvalidOperationException("Solo puede eliminar del historial solicitudes aceptadas o rechazadas.");

            await _friendRequestWriteRepository.UpdateAsync(requestId, req =>
            {
                req.IsVisibleForSender = false;
            });
        }

        // ==========================================
        // CONSULTAS Y BÚSQUEDAS
        // ==========================================

        public async Task<IEnumerable<EligibleUserVM>> GetEligibleUsersForRequestAsync(Guid currentUserId, string? searchTerm = null)
        {
            // Obtenemos todos los usuarios activos a través del servicio
            var allUsers = await _accountServiceForWebApp.GetAllAsync();

            var query = allUsers.Where(u => u.Id != currentUserId).AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLower();
                query = query.Where(u => u.UserName.ToLower().Contains(term) ||
                                       u.Name.ToLower().Contains(term) ||
                                       u.LastName.ToLower().Contains(term));
            }

            var potentialUsers = query.ToList();
            var eligibleUsers = new List<EligibleUserReadDto>();

            var myFriendships = await _friendshipReadRepository.GetAllAsync(f =>
                (f.UserId == currentUserId || f.FriendId == currentUserId)
                && f.Status == FriendShipRequestStatus.Accepted);

            var currentFriendsIds = myFriendships
                .Select(f => f.UserId == currentUserId ? f.FriendId : f.UserId)
                .ToList();

            foreach (var user in potentialUsers)
            {
                if (currentFriendsIds.Contains(user.Id))
                    continue;

                if (await _friendRequestReadRepository.HasPendingRequestBetweenUsersAsync(currentUserId.ToString(), user.Id.ToString()))
                    continue;

                // Cálculo simplificado de amigos en común
                var userFriendships = await _friendshipReadRepository.GetAllAsync(f =>
                    (f.UserId == user.Id || f.FriendId == user.Id)
                    && f.Status == FriendShipRequestStatus.Accepted);

                var userFriendsIds = userFriendships
                    .Select(f => f.UserId == user.Id ? f.FriendId : f.UserId)
                    .ToList();

                int commonFriends = currentFriendsIds.Intersect(userFriendsIds).Count();

                eligibleUsers.Add(new EligibleUserReadDto(
                    user.Id,
                    $"{user.Name} {user.LastName}",
                    user.UserName,
                    user.ProfilePicturePath,
                    commonFriends
                ));
            }

            return _mapper.Map<IEnumerable<EligibleUserVM>>(eligibleUsers);
        }

        // ==========================================
        // MÉTODOS GENÉRICOS (READ)
        // ==========================================

        public async Task<IReadOnlyList<FriendRequestReadDto>> GetAllAsync()
        {
            var requests = await _friendRequestReadRepository.GetAllAsync();
            return _mapper.Map<IReadOnlyList<FriendRequestReadDto>>(requests);
        }

        public async Task<FriendRequestReadDto> GetByIdAsync(Guid id)
        {
            var request = await _friendRequestReadRepository.GetByIdAsync(id);
            return _mapper.Map<FriendRequestReadDto>(request);
        }

        public async Task<int> GetPendingCountAsync(string userId)
        {
            // No necesita mapeo, es un int directo
            return await _friendRequestReadRepository.GetPendingCountAsync(userId);
        }

        public async Task<List<ReceivedRequestVM>> GetPendingAsync(string userId)
        {
            // 1. Obtener las entidades desde el repositorio de negocio
            var requests = await _friendRequestReadRepository.GetPendingRequestsForUserAsync(userId);

            // 2. Mapear entidades a DTOs de lectura (Los strings de usuario van vacíos inicialmente)
            var dtos = _mapper.Map<List<FriendRequestReadDto>>(requests);

            // 3. Obtener todos los usuarios del sistema de cuentas para rellenar los datos
            var allUsers = await _accountServiceForWebApp.GetAllAsync();
            var usersDictionary = allUsers.ToDictionary(u => u.Id);

            // 4. Completar la información de los usuarios en los DTOs usando la sintaxis 'with'
            var completedDtos = dtos.Select(dto =>
            {
                usersDictionary.TryGetValue(dto.SenderId, out var sender);
                usersDictionary.TryGetValue(dto.ReceiverId, out var receiver);

                return dto with
                {
                    SenderFullName = sender != null ? $"{sender.Name} {sender.LastName}" : "Usuario",
                    SenderUserName = sender != null ? sender.UserName : string.Empty,
                    SenderProfilePictureUrl = sender?.ProfilePicturePath,

                    ReceiverFullName = receiver != null ? $"{receiver.Name} {receiver.LastName}" : "Usuario",
                    ReceiverUserName = receiver != null ? receiver.UserName : string.Empty,
                    ReceiverProfilePictureUrl = receiver?.ProfilePicturePath
                };
            }).ToList();

            // 5. Mapear los DTOs completamente llenos a la lista de ViewModels para la vista
            var viewModels = _mapper.Map<List<ReceivedRequestVM>>(completedDtos);

            return viewModels;
        }


        // Si necesitas obtener las enviadas también:
        public async Task<List<SentRequestVM>> GetSentAsync(string userId)
        {
            // 1. Traes las solicitudes enviadas desde tu base de datos de negocio
            var requests = await _friendRequestReadRepository.GetSentRequestsForUserAsync(userId);

            var filteredRequests = requests
                .Where(r => (r.IsVisibleForSender))
                .ToList();

            // 2. Mapeas a la lista de DTOs iniciales (con strings vacíos desde AutoMapper)
            var dtos = _mapper.Map<List<FriendRequestReadDto>>(filteredRequests);

            // 3. Obtienes todos los usuarios del sistema de cuentas
            var allUsers = await _accountServiceForWebApp.GetAllAsync();

            // 4. Convertimos la lista de usuarios en un diccionario mapeado por Id para búsquedas O(1)
            var usersDictionary = allUsers.ToDictionary(u => u.Id);

            // 5. Unes la información rellenando los records con los datos reales de la cuenta
            var completeDtos = dtos.Select(dto =>
            {
                // Buscamos si existe la información del Sender y del Receiver en el diccionario
                usersDictionary.TryGetValue(dto.SenderId, out var sender);
                usersDictionary.TryGetValue(dto.ReceiverId, out var receiver);

                // Retornamos el record modificado usando la palabra clave 'with'
                return dto with
                {
                    SenderFullName = sender != null ? $"{sender.Name} {sender.LastName}" : "Usuario",
                    SenderUserName = sender != null ? sender.UserName : string.Empty,
                    SenderProfilePictureUrl = sender?.ProfilePicturePath,

                    ReceiverFullName = receiver != null ? $"{receiver.Name} {receiver.LastName}" : "Usuario",
                    ReceiverUserName = receiver != null ? receiver.UserName : string.Empty,
                    ReceiverProfilePictureUrl = receiver?.ProfilePicturePath,

                    

                    // Mantenemos o recalculamos propiedades adicionales si fuera necesario
                    CommonFriendsCount = 0
                };
            }).ToList();

            var viewModels = _mapper.Map<List<SentRequestVM>>(completeDtos);

            return viewModels;
        }


    }
}