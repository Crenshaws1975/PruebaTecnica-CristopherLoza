using SALA_CINE.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SALA_CINE.Services
{
    public interface IPeliculaService
    {
        Task<IEnumerable<pelicula>> GetAllAsync();
        Task<pelicula?> GetByIdAsync(int id);
        Task AddAsync(pelicula pelicula);
        Task UpdateAsync(pelicula pelicula);
        Task DeleteAsync(int id);

        // Métodos relacionados con la lógica de negocio
        Task<IEnumerable<pelicula>> BuscarPorNombreAsync(string nombre);
        Task<IEnumerable<pelicula>> BuscarPorFechaAsync(string fecha);
        Task<object> BuscarPorSalaAsync(string nombre);
        Task<object> SalaMenos3PeliculasAsync(string nombre);
        Task<object> SalaCon3a5PeliculasAsync(string nombre);
        Task<object> SalaMas5NoDisponibleAsync(string nombre);
    }
}