using Application.Interfaces.Generics;
using Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IFriendReadRepository : IGenericReadRepository<Friendship> 
    {
        Task<List<string>> GetActiveFriendIdsAsync(string userId);
        Task<Friendship?> GetFriendshipBetweenUsersAsync(string userId1, string userId2);
    }
}
