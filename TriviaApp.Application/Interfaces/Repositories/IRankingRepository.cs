using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TriviaApp.Domain.Entities;

namespace TriviaApp.Application.Interfaces.Repositories
{
    public interface IRankingRepository
    {
        Task<IEnumerable<Ranking>> GetRankingAsync();
    }
}
