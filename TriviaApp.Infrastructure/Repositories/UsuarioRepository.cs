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
    public class UsuarioRepository: IUsuarioRepository
    {
        private readonly DapperContext _context;

        public UsuarioRepository(DapperContext dapperContext)
        {
            _context = dapperContext;
        }

        public async Task<int> AddUsuarioAsync(string username, string passwordHash)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@Username", username);
            parameters.Add("@PasswordHash", passwordHash);

            return await connection.ExecuteAsync(
                "SP_AddUsuario",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<Usuario?> LoginByUsernameAsync(string username)
        {
            using var connection = _context.CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<Usuario>(
                "SP_LoginByUsername",
                new { Username = username },
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
