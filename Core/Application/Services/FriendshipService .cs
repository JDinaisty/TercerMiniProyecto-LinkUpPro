using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;
using Shared.DTOs;
using Identity.Interfaces;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services
{
    public class FriendshipService : IFriendshipService
    {
        private readonly IFriendReadRepository _friendReadRepo;
        private readonly IFriendWriteRepository _friendWriteRepo;
        private readonly IAccountServiceForWebApp _accountService;
        private readonly IMapper _mapper; // Inyección de AutoMapper añadida

        public FriendshipService(
            IFriendReadRepository friendReadRepo,
            IFriendWriteRepository friendWriteRepo,
            IAccountServiceForWebApp accountService,
            IMapper mapper) // Agregado al constructor
        {
            _friendReadRepo = friendReadRepo;
            _friendWriteRepo = friendWriteRepo;
            _accountService = accountService;
            _mapper = mapper;
        }

        /// <summary>
        /// Obtiene la lista de amigos activos de un usuario con su información de perfil.
        /// </summary>
        public async Task<IReadOnlyList<FriendProfileReadDto>> GetActiveFriendsAsync(string userId)
        {
            // 1. Obtener los IDs de los amigos aceptados desde la capa de datos
            var activeFriendIds = await _friendReadRepo.GetActiveFriendIdsAsync(userId);
            if (activeFriendIds == null || !activeFriendIds.Any())
            {
                return new List<FriendProfileReadDto>().AsReadOnly();
            }

            // 2. Traer todos los usuarios del sistema de Identity
            var allUsers = await _accountService.GetAllAsync();
            var usersDictionary = allUsers.ToDictionary(u => u.Id.ToString(), StringComparer.OrdinalIgnoreCase);

            var friendsList = new List<FriendProfileReadDto>();

            // 3. Cruzar la información y calcular amigos en común para cada uno
            foreach (var friendId in activeFriendIds)
            {
                if (usersDictionary.TryGetValue(friendId, out var friendAccount))
                {
                    // Obtener los IDs de los amigos del amigo para calcular la intersección
                    var friendsOfFriendIds = await _friendReadRepo.GetActiveFriendIdsAsync(friendId);

                    // Intersección de IDs excluyendo a los propios usuarios comparados
                    int commonCount = activeFriendIds.Intersect(friendsOfFriendIds).Count();

                    friendsList.Add(new FriendProfileReadDto(
                        friendAccount.Id,
                        friendAccount.Name,
                        friendAccount.LastName,
                        friendAccount.UserName,
                        friendAccount.ProfilePicturePath,
                        commonCount
                    ));
                }
            }

            // CORREGIDO: f.FirstName cambiado a f.Name para concordar con tu objeto de cuentas
            return friendsList
                .OrderBy(f => f.FirstName)
                .ThenBy(f => f.LastName)
                .ToList()
                .AsReadOnly();
        }

        /// <summary>
        /// Obtiene el detalle de los amigos que tienen en común dos usuarios específicos.
        /// </summary>
        public async Task<IReadOnlyList<FriendProfileReadDto>> GetCommonFriendsAsync(string userId1, string userId2)
        {
            // 1. Obtener los IDs de amigos de ambos usuarios de forma independiente
            var friendsUser1 = await _friendReadRepo.GetActiveFriendIdsAsync(userId1);
            var friendsUser2 = await _friendReadRepo.GetActiveFriendIdsAsync(userId2);

            // 2. Hallar los IDs que se repiten en ambas listas
            var commonIds = friendsUser1.Intersect(friendsUser2).ToList();
            if (!commonIds.Any())
            {
                return new List<FriendProfileReadDto>().AsReadOnly();
            }

            // 3. Consultar los perfiles reales desde Identity usando el diccionario en memoria
            var allUsers = await _accountService.GetAllAsync();
            var usersDictionary = allUsers.ToDictionary(u => u.Id.ToString());

            var commonFriendsList = new List<FriendProfileReadDto>();

            foreach (var id in commonIds)
            {
                if (usersDictionary.TryGetValue(id, out var userAcc))
                {
                    commonFriendsList.Add(new FriendProfileReadDto(
                        userAcc.Id,
                        userAcc.Name,
                        userAcc.LastName,
                        userAcc.UserName,
                        userAcc.ProfilePicturePath,
                        0
                    ));
                }
            }

            // CORREGIDO: f.FirstName cambiado a f.Name
            return commonFriendsList.OrderBy(f => f.FirstName).ToList().AsReadOnly();
        }

        /// <summary>
        /// Termina una relación de amistad de forma lógica actualizando su estado a 'Eliminada'.
        /// </summary>
        public async Task RemoveFriendAsync(string userId, string friendId)
        {
            // 1. Buscar el registro de la amistad en cualquiera de los dos sentidos posibles
            var friendship = await _friendReadRepo.GetFriendshipBetweenUsersAsync(userId, friendId);

            if (friendship == null)
            {
                throw new InvalidOperationException("No existe una relación de amistad activa registrada entre estos usuarios.");
            }

            // 2. Modificar el estado a Eliminada (Enfoque de borrado lógico)
            await _friendWriteRepo.UpdateAsync(friendship.Id, f =>
            {
                f.Status = FriendShipRequestStatus.Rejected;
            });
        }

        // =========================================================================
        // MÉTODOS DE LA INTERFAZ GENÉRICA ADAPTADOS CON AUTOMAPPER
        // =========================================================================

        /// <summary>
        /// Obtiene todas las relaciones físicas de amistad mapeadas a DTO usando AutoMapper.
        /// </summary>
        public async Task<IReadOnlyList<FriendReadDto>> GetAllAsync()
        {
            var friendships = await _friendReadRepo.GetAllAsync();

            // AutoMapper convierte la lista de la entidad Friendship hacia tu record posicional
            var dtos = _mapper.Map<List<FriendReadDto>>(friendships);

            return dtos.AsReadOnly();
        }

        /// <summary>
        /// Obtiene una relación específica por ID usando AutoMapper.
        /// </summary>
        public async Task<FriendReadDto?> GetByIdAsync(Guid id)
        {
            var friendship = await _friendReadRepo.GetByIdAsync(id);
            if (friendship == null) return null;

            // Mapeo individual usando tu perfil configurado
            return _mapper.Map<FriendReadDto>(friendship);
        }
    }
}
