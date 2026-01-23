using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TriviaApp.Domain.Entities;

namespace TriviaApp.Application.Interfaces.Services
{
    public interface IRankingService
    {
        Task<IEnumerable<Ranking>> GetRankingAsync();
    }
}
