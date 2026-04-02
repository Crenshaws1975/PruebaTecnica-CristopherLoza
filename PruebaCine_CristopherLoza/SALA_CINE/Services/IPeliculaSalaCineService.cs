using SALA_CINE.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SALA_CINE.Services
{
    public interface IPeliculaSalaCineService
    {
        Task<IEnumerable<pelicula_sala_cine>> GetAllAsync();
        Task<pelicula_sala_cine?> GetByIdAsync(int id);
        Task AddAsync(pelicula_sala_cine entity);
        Task UpdateAsync(pelicula_sala_cine entity);
        Task DeleteAsync(int id);
    }
}