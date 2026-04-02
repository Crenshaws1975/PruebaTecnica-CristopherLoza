using SALA_CINE.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SALA_CINE.Repositories
{
    public interface IPeliculaRepository
    {
        Task<IEnumerable<pelicula>> GetAllAsync();
        Task<pelicula?> GetByIdAsync(int id);
        Task AddAsync(pelicula pelicula);
        Task UpdateAsync(pelicula pelicula);
        Task DeleteAsync(pelicula pelicula);
        Task<bool> ExistsAsync(int id);

        Task<IEnumerable<pelicula>> GetByNombreAsync(string nombre);
        Task<IEnumerable<pelicula>> GetByFechaPublicacionAsync(DateOnly fecha);
        Task<IEnumerable<pelicula>> GetPeliculasBySalaNombreAsync(string nombreSala);
        Task<int> CountPeliculasBySalaAsync(int idSala);
        Task<sala_cine?> GetSalaByNombreAsync(string nombre);
    }
}