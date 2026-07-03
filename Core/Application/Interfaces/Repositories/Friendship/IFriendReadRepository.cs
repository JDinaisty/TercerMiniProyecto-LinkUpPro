using Application.Interfaces.Generics;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Repositories
{
    public interface IFriendReadRepository : IGenericReadRepository<Friendship> 
    {
        Task<List<string>> GetActiveFriendIdsAsync(string userId);
        Task<Friendship?> GetFriendshipBetweenUsersAsync(string userId1, string userId2);
    }
}
