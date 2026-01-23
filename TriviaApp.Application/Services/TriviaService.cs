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
    public class TriviaService: ITriviaService
    {
        private readonly ITriviaRepository _repository;

        public TriviaService(ITriviaRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Categoria>> GetCategoriasAsync()
        {
            return await _repository.GetCategoriasAsync();
        }

        public async Task<IEnumerable<Pregunta>> GetTriviaAsync(int categoriaId)
        {
            var preguntas = (await _repository.GetPreguntasByCategoriaAsync(categoriaId)).ToList();

            foreach (var pregunta in preguntas)
            {
                var respuestas = await _repository.GetRespuestaByPreguntaAsync(pregunta.PreguntaId);
                pregunta.Respuestas = respuestas.ToList();
            }

            return preguntas;
        }
    }
}
