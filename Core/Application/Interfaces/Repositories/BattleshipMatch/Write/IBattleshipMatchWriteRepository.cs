using Application.Interfaces.Generics;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Repositories.BattleshipMatch.Read
{
    public interface IBattleshipMatchWriteRepository : IGenericWriteRepository<Match>  { }
}
