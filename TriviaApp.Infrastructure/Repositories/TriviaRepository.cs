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
    public class TriviaRepository: ITriviaRepository
    {
        private readonly DapperContext _dapperContext;

        public TriviaRepository(DapperContext dapperContext)
        {
            _dapperContext = dapperContext;
        }

        public async Task<IEnumerable<Categoria>> GetCategoriasAsync()
        {
            using var connection = _dapperContext.CreateConnection();

            return await connection.QueryAsync<Categoria>(
                "SP_GetCategorias",
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<IEnumerable<Pregunta>> GetPreguntasByCategoriaAsync(int categoriaId)
        {
            using var connection = _dapperContext.CreateConnection();

            return await connection.QueryAsync<Pregunta>(
                "SP_GetPreguntasByCategoria",
                new { CategoriaId = categoriaId },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<IEnumerable<Respuesta>> GetRespuestaByPreguntaAsync(int preguntaId)
        {
            using var connection = _dapperContext.CreateConnection();

            return await connection.QueryAsync<Respuesta>(
                "SP_GetRespuestasByPregunta",
                new { PreguntaId = preguntaId },
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
