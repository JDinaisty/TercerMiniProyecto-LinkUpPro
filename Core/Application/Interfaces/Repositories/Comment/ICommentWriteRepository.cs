using Application.Interfaces.Generics;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Repositories
{
    public interface ICommentWriteRepository : IGenericWriteRepository<Comment>
    {
        Task LogicalDeleteAsync(Guid commentId);
    }
}
