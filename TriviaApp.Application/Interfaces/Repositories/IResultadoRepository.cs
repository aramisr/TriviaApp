using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TriviaApp.Domain.Entities;

namespace TriviaApp.Application.Interfaces.Repositories
{
    public interface IResultadoRepository
    {
        Task SaveResultadoAsync(Resultado resultado);
        Task<IEnumerable<Resultado>> GetHistorialAsync(int usuarioId);
    }
}
