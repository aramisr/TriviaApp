using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TriviaApp.Application.Interfaces.Repositories;
using TriviaApp.Application.Interfaces.Services;
using TriviaApp.Domain.Entities;

namespace TriviaApp.Application.Services
{
    public class RankingService : IRankingService
    {
        private readonly IRankingRepository _repository;

        public RankingService(IRankingRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Ranking>> GetRankingAsync()
        {
            return await _repository.GetRankingAsync();
        }
    }
}
