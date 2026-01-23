using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TriviaApp.Application.Interfaces.Repositories;
using TriviaApp.Domain.Entities;
using TriviaApp.Infrastructure.Contexts;

namespace TriviaApp.Infrastructure.Repositories
{
    public class RankingRepository : IRankingRepository
    {
        private readonly DapperContext _dapperContext;

        public RankingRepository(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }

        public async Task<IEnumerable<Ranking>> GetRankingAsync()
        {
            using var connection = _dapperContext.CreateConnection();

            return await connection.QueryAsync<Ranking>(
                "SP_GetRanking",
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
