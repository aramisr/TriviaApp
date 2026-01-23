using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TriviaApp.Domain.Entities;

namespace TriviaApp.Application.Interfaces.Repositories
{
    public interface IUsuarioRepository
    {
        Task<int> SaveUsuarioAsync(string username, string passwordHash);
        Task<Usuario> LoginByUsernameAsync(string username);
    }
}
