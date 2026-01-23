using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TriviaApp.Domain.Entities;

namespace TriviaApp.Application.Interfaces.Repositories
{
    public interface ITriviaRepository
    {
        Task<IEnumerable<Categoria>> GetCategoriasAsync();
        Task<IEnumerable<Pregunta>> GetPreguntasByCategoriaAsync(int categoriaId);
        Task<IEnumerable<Respuesta>> GetRespuestaByPreguntaAsync(int preguntaId);
    }
}
