using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TriviaApp.Application.Interfaces.Repositories;
using TriviaApp.Application.Interfaces.Services;
using TriviaApp.Domain.Entities;
using TriviaApp.Infrastructure.Contexts;

namespace TriviaApp.Infrastructure.Repositories
{
    public class ResultadoRepository : IResultadoRepository
    {
        private readonly DapperContext _dapperContext;

        public ResultadoRepository(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }

        public async Task SaveResultadoAsync(Resultado resultado)
        {
            using var connection = _dapperContext.CreateConnection();

            await connection.ExecuteAsync(
                "SP_SaveResultadoPartida",
                new
                {
                    resultado.UsuarioId,
                    resultado.CategoriaId,
                    resultado.Puntaje
                },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<IEnumerable<Resultado>> GetHistorialAsync(int usuarioId)
        {
            using var connection = _dapperContext.CreateConnection();

            return await connection.QueryAsync<Resultado>(
                "SP_GetHistorialByUsuario",
                new { UsuarioId = usuarioId },
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
