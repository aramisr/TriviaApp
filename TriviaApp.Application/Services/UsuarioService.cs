using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using TriviaApp.Application.Interfaces.Repositories;
using TriviaApp.Application.Interfaces.Services;
using TriviaApp.Domain.Entities;

namespace TriviaApp.Application.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repository;

        public UsuarioService(IUsuarioRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> SaveUsuarioAsync(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                throw new Exception("Usuario y contraseña son obligatorios");

            var passwordHash = HashPassword(password);

            return await _repository.SaveUsuarioAsync(username, passwordHash);
        }

        public async Task<Usuario?> LoginAsync(string username, string password)
        {
            var usuario = await _repository.LoginByUsernameAsync(username);

            if (usuario == null)
                return null;

            var passwordHash = HashPassword(password);

            return usuario.PasswordHash == passwordHash ? usuario : null;
        }

        private static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}
