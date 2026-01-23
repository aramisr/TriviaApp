using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TriviaApp.Domain.Entities;

namespace TriviaApp.Application.Interfaces.Services
{
    public interface IUsuarioService
    {
        Task<int> SaveUsuarioAsync(string username, string password);
        Task<Usuario?> LoginAsync(string username, string password);
    }
}
