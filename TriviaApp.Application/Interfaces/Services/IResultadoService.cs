using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TriviaApp.Domain.Entities;

namespace TriviaApp.Application.Interfaces.Services
{
    public interface IResultadoService
    {
        Task SaveResultadoAsync(int usuarioId, int categoriaId, int puntaje);
        Task<IEnumerable<Resultado>> GetHistorialAsync(int usuarioId);
    }
}
