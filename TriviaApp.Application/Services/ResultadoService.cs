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
    public class ResultadoService : IResultadoService
    {
        private readonly IResultadoRepository _repository;

        public ResultadoService(IResultadoRepository repository)
        {
            _repository = repository;
        }

        public async Task SaveResultadoAsync(int usuarioId, int categoriaId, int puntaje)
        {
            if (puntaje < 0 || puntaje > 3)
                throw new Exception("Puntaje inválido");

            var resultado = new Resultado
            {
                UsuarioId = usuarioId,
                CategoriaId = categoriaId,
                Puntaje = puntaje
            };

            await _repository.SaveResultadoAsync(resultado);
        }

        public async Task<IEnumerable<Resultado>> GetHistorialAsync(int usuarioId)
        {
            return await _repository.GetHistorialAsync(usuarioId);
        }
    }
}
