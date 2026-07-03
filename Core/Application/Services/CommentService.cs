using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.ViewModels;
using AutoMapper;
using Domain.Entities;
using Identity.Interfaces;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services
{
    public class CommentService : ICommentService
    {
        private readonly ICommentReadRepository _commentReadRepository;
        private readonly ICommentWriteRepository _commentWriteRepository;
        private readonly IAccountServiceForWebApp _accountService;
        private readonly IMapper _mapper;

        public CommentService(ICommentReadRepository readRepo, ICommentWriteRepository writeRepo, IAccountServiceForWebApp accountService, IMapper mapper)
        {
            _commentReadRepository = readRepo;
            _commentWriteRepository = writeRepo;
            _accountService = accountService;
            _mapper = mapper;
        }

        public async Task Create(CommentWriteDto dto)
        {
            await _commentWriteRepository.CreateAsync(new Comment
            {
                Id = Guid.NewGuid(),
                PostId = dto.PostId,
                ParentCommentId = dto.ParentCommentId,
                Content = dto.Content,
                UserId = dto.UserId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            });
        }

        public async Task Desactivate(Guid id)
        {
            // El Repositorio debe hacer un Borrado Lógico (IsActive = false).
            await _commentWriteRepository.LogicalDeleteAsync(id);
        }

        public async Task Update(Guid id, CommentWriteDto dto)
        {
            await _commentWriteRepository.UpdateAsync(id, c =>
            {
                c.Content = dto.Content;
            });
        }

        public async Task<IEnumerable<CommentViewModel>> GetCommentsByPostIdAsync(Guid postId)
        {
            // 1. Obtenemos TODOS los comentarios del post (Activos e Inactivos)
            var allEntities = await _commentReadRepository.GetAllAsync(c => c.PostId == postId);
            var result = new List<CommentViewModel>();

            // 2. Filtramos los comentarios principales
            var mainComments = allEntities.Where(c => c.ParentCommentId == null).OrderBy(c => c.CreatedAt).ToList();

            foreach (var main in mainComments)
            {
                // Obtenemos las respuestas (solo las activas)
                var repliesForMain = allEntities
                    .Where(r => r.ParentCommentId == main.Id && r.IsActive)
                    .OrderBy(r => r.CreatedAt)
                    .ToList();

                // 3. Regla Rúbrica: Si está eliminado (inactivo) y NO tiene respuestas, lo escondemos.
                if (!main.IsActive && !repliesForMain.Any()) continue;

                var vm = _mapper.Map<CommentViewModel>(main);

                // 4. Regla Rúbrica: Si está eliminado pero TIENE respuestas, conservamos el hilo
                if (!main.IsActive)
                {
                    vm.Content = "Este comentario fue eliminado.";
                    vm.AuthorName = "Usuario";
                    vm.AuthorUsername = "eliminado";
                    vm.AuthorProfilePicture = null;
                }
                else
                {
                    // Enriquecer (Hydrate) el usuario del comentario principal
                    var user = await _accountService.GetByIdAsync(main.UserId);
                    if (user != null)
                    {
                        vm.AuthorName = $"{user.Name} {user.LastName}";
                        vm.AuthorUsername = user.UserName;
                        vm.AuthorProfilePicture = user.ProfilePicturePath;
                    }
                }

                // 5. Mapear y Enriquecer las respuestas
                var replyVMs = new List<CommentViewModel>();
                foreach (var reply in repliesForMain)
                {
                    var rVm = _mapper.Map<CommentViewModel>(reply);
                    var rUser = await _accountService.GetByIdAsync(reply.UserId);
                    if (rUser != null)
                    {
                        rVm.AuthorName = $"{rUser.Name} {rUser.LastName}";
                        rVm.AuthorUsername = rUser.UserName;
                        rVm.AuthorProfilePicture = rUser.ProfilePicturePath;
                    }
                    replyVMs.Add(rVm);
                }

                vm.Replies = replyVMs;
                result.Add(vm);
            }

            return result;
        }

        public async Task<CommentReadDto> GetByIdAsync(Guid id) => _mapper.Map<CommentReadDto>(await _commentReadRepository.GetByIdAsync(id));

        public Task Activate(Guid id) => throw new NotImplementedException();
        public Task<IReadOnlyList<CommentReadDto>> GetAllAsync() => throw new NotImplementedException();
    }
}